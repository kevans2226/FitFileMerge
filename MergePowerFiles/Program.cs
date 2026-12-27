using Dynastream.Fit;

static class Program
{
	private const byte TimestampFieldNum = 253;
	private const byte StartTimeFieldNum = 2;
	private const byte PowerFieldNum = 7;
	private const byte LapAvgPowerFieldNum = 20;
	private const byte LapMaxPowerFieldNum = 21;
	private const byte LapTotalWorkFieldNum = 48;

	public static int Main(string[] args)
	{
        #if DEBUG 
        args = new string[] { 
            "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/Downloads/Garmin.fit", 
            "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/Downloads/Wahoo.fit",
            "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/Downloads/Output.fit"
        };
        
        #endif
		if (args.Length != 3)
		{
			Console.Error.WriteLine("Usage: MergePowerFiles <activity.fit> <power.fit> <output.fit>");
			return 2;
		}

		try
		{
			var activityPath = Path.GetFullPath(args[0]);
			var powerPath = Path.GetFullPath(args[1]);
			var outputPath = Path.GetFullPath(args[2]);
			var inputPaths = new[] { activityPath, powerPath }.ToHashSet(StringComparer.Ordinal);
			if (inputPaths.Contains(outputPath))
			{
				throw new ArgumentException("The output path must be different from both input paths.");
			}

			using var activityStream = new FileStream(activityPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using var powerStream = new FileStream(powerPath, FileMode.Open, FileAccess.Read, FileShare.Read);
			using var outputStream = new FileStream(outputPath, FileMode.Create, FileAccess.ReadWrite, FileShare.None);
			MergeFitFiles(activityStream, powerStream, outputStream);
			Console.WriteLine($"Merged FIT file written to: {outputPath}");
			return 0;
		}
		catch (Exception exception)
		{
			Console.Error.WriteLine($"Error: {exception.Message}");
			return 1;
		}
	}

	private static void MergeFitFiles(Stream activityStream, Stream powerStream, Stream outputStream)
	{
		var activityMessages = ReadMessages(activityStream);
		var powerMessages = ReadMessages(powerStream);
		var powerByTimestamp = powerMessages
			.Where(message => message.Num == MesgNum.Record)
			.Select(message => new
			{
				Timestamp = GetTimestamp(message),
				Power = GetUInt16Field(message, PowerFieldNum)
			})
			.Where(sample => sample.Timestamp.HasValue && sample.Power.HasValue)
			.GroupBy(sample => sample.Timestamp.GetValueOrDefault())
			.ToDictionary(group => group.Key, group => group.Last().Power.GetValueOrDefault());

		var mergedSamples = new List<(uint Timestamp, ushort Power)>();
		foreach (var record in activityMessages.Where(message => message.Num == MesgNum.Record))
		{
			var timestamp = GetTimestamp(record);
			if (timestamp.HasValue && powerByTimestamp.TryGetValue(timestamp.Value, out var power))
			{
				record.SetFieldValue(PowerFieldNum, power);
				mergedSamples.Add((timestamp.Value, power));
			}
		}

		if (mergedSamples.Count == 0)
		{
			throw new InvalidOperationException("No activity records had an exact timestamp match with a power record containing power.");
		}

		foreach (var lap in activityMessages.Where(message => message.Num == MesgNum.Lap))
		{
			UpdateLapPower(lap, mergedSamples);
		}

		var encoder = new Encode(ProtocolVersion.V20);
		encoder.Open(outputStream);
		foreach (var message in activityMessages)
		{
			encoder.Write(message);
		}
		encoder.Close();
	}

	private static List<Mesg> ReadMessages(Stream input)
	{
		var messages = new List<Mesg>();
		var decoder = new Decode();
		decoder.MesgEvent += (_, eventArgs) => messages.Add(eventArgs.mesg);

		decoder.Read(input);
		return messages;
	}

	private static void UpdateLapPower(Mesg lap, List<(uint Timestamp, ushort Power)> samples)
	{
		var startTime = GetUInt32Field(lap, StartTimeFieldNum);
		var endTime = GetTimestamp(lap);
		if (!startTime.HasValue || !endTime.HasValue || endTime.Value <= startTime.Value)
		{
			return;
		}

		var lapSamples = samples
			.Where(sample => sample.Timestamp >= startTime.Value && sample.Timestamp <= endTime.Value)
			.OrderBy(sample => sample.Timestamp)
			.ToList();
		if (lapSamples.Count == 0)
		{
			return;
		}

		var elapsedSeconds = endTime.Value - startTime.Value;
		double work = 0;
		var previousTimestamp = startTime.Value;
		var previousPower = lapSamples[0].Power;

		foreach (var sample in lapSamples)
		{
			var interval = sample.Timestamp - previousTimestamp;
			work += (previousPower + sample.Power) / 2.0 * interval;
			previousTimestamp = sample.Timestamp;
			previousPower = sample.Power;
		}

		work += previousPower * (endTime.Value - previousTimestamp);
		var averagePower = (ushort)Math.Clamp((int)Math.Round(work / elapsedSeconds), 0, ushort.MaxValue);
		var maxPower = lapSamples.Max(sample => sample.Power);
		var totalWork = (uint)Math.Clamp((long)Math.Round(work), 0, uint.MaxValue);

		lap.SetFieldValue(LapAvgPowerFieldNum, averagePower);
		lap.SetFieldValue(LapMaxPowerFieldNum, maxPower);
		lap.SetFieldValue(LapTotalWorkFieldNum, totalWork);
	}

	private static uint? GetTimestamp(Mesg message) => GetUInt32Field(message, TimestampFieldNum);

	private static uint? GetUInt32Field(Mesg message, byte fieldNumber)
	{
		var value = message.GetFieldValue(fieldNumber);
		return value is null ? null : Convert.ToUInt32(value);
	}

	private static ushort? GetUInt16Field(Mesg message, byte fieldNumber)
	{
		var value = message.GetFieldValue(fieldNumber);
		return value is null ? null : Convert.ToUInt16(value);
	}
}
