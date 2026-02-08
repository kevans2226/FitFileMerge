using System;
using System.Collections.Generic;
using System.IO;
using Dynastream.Fit;

class Program
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("Usage: FitMessageOrder <path-to-fit-file>");
            return;
        }

        string fitFilePath = args[0];

        if (!System.IO.File.Exists(fitFilePath))
        {
            Console.WriteLine("File not found.");
            return;
        }

        var messageCounts = new Dictionary<string, int>();
        int sequence = 0;

        using var fitStream = new FileStream(fitFilePath, FileMode.Open, FileAccess.Read);

        var decode = new Decode();
        var broadcaster = new MesgBroadcaster();

        decode.MesgEvent += (sender, e) =>
        {
            sequence++;
            string name = e.mesg.Name;

            //Console.WriteLine($"{sequence:00000}: DATA       {name}");

            if (!messageCounts.ContainsKey(name))
                messageCounts[name] = 0;

            messageCounts[name]++;
        };

        decode.MesgDefinitionEvent += (sender, e) =>
        {
            sequence++;
            Console.WriteLine($"{e}"); 
            // string name = e.mesg.Name;

            // Console.WriteLine($"{sequence:00000}: DEFINITION {name}");
        };

        if (!decode.IsFIT(fitStream))
        {
            Console.WriteLine("Not a valid FIT file.");
            return;
        }

        fitStream.Position = 0;

        decode.Read(fitStream);

        Console.WriteLine("\n=== Message Counts ===");
        foreach (var kvp in messageCounts)
        {
            Console.WriteLine($"{kvp.Key}: {kvp.Value}");
        }
    }
}
