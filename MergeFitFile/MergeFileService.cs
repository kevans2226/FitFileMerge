using System.Collections.Generic;
using System.Threading.Tasks;
using FitFileModifierLibrary;
using System.IO; 
using System; 
using FitFileModifierLibrary.Data.Model;
namespace MergeFitFile;

public class MergeFileService
{
    public delegate void ConsoleMessageEventHandler(object sender, string message);
    public delegate void ProgressChangedEventHandler(object sender, decimal percentage);

    public event ConsoleMessageEventHandler ConsoleMessage;
    public event ConsoleMessageEventHandler ConsoleErrorMessage;
    public event ProgressChangedEventHandler ProgressChanged;
    public event EventHandler<ClimbDetectedEventArgs> ClimbDetected;

    public async Task<int> MergeFiles(string bike, string virtualFile, string outputFilePath)
    {
        // Implement the logic to merge the two files and save to the output file.
        // This is a placeholder for the actual merging logic.
        // You can use libraries or custom code to read the contents of file1 and file2,
        // combine them, and write the result to outputFilePath.

        List<string> virtFiles = new List<string> { virtualFile };
        var result = await MergeFiles(bike, virtFiles, outputFilePath);

        return 1; 
    }

    public async Task<int> MergeFiles(string bike, List<string> virt, string outputFile)
    {
        var virtFilesString = string.Join(',', virt); 
        WriteToConsole($"Bike File: {bike}");
        WriteToConsole($"Virtual File {virt[0]}");

        FitFileLibrary library = new FitFileLibrary();

        library.ConsoleMessageEvent += async (sender, message) => { WriteToConsole(message); };
        library.ClimbDetectedEvent += (sender, climb) =>
        {
            ClimbDetected?.Invoke(this, climb);
        };
        library.PercentageDoneEvent += (sender, percentage) =>
        {
            ProgressChanged?.Invoke(this, percentage);
            return Task.CompletedTask;
        };
        FileStream bikeStream = new FileStream(bike, FileMode.Open);

        List<Stream> virtStream = new List<Stream>();
        foreach (string file in virt)
        {
            var stream = new FileStream(file, FileMode.Open);
            virtStream.Add(stream);
        }

        try
        {
            using (var outputStream = await library.MergeFile(bikeStream, virtStream))
            {
                outputStream.Seek(0, SeekOrigin.Begin);
                using (FileStream outputFileSream = File.OpenWrite(outputFile))
                {
                    WriteToConsole("Outputing Stream to File");
                    await outputStream.CopyToAsync(outputFileSream);
                    WriteToConsole($"File is written to {outputFile}");
                }
            }

            return 0;
        }
        catch (Exception e)
        {
            WriteToConsoleError(e.Message);
            WriteToConsoleError(e.StackTrace);
            throw new Exception($"Failed to merge file {bike} and {virtFilesString}", e); 
        }
    }

    private void WriteToConsole(string message)
    {
        ConsoleMessage?.Invoke(this, message);
    }

    private void WriteToConsoleError(string message)
    {
        ConsoleErrorMessage?.Invoke(this, message);
    }
}