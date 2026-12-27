using FitFileModifierLibrary;
using File = Dynastream.Fit.File;

namespace FitFileToJson;

public class FitFileToJson
{
    public static async Task<int> Main(string[] args)
    {
        var file = "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/FIT Files/Cycling/IndoorCycling/2026-01-13-05-04-27.fit"; 
            
        FileStream stream = new FileStream(file, FileMode.Open, FileAccess.Read);
        FitDecoder decoder = new FitDecoder(stream, File.Activity);

        if (decoder.Decode())
        {
            Console.WriteLine("Decoded");
            return 0; 
        }
        else
        {
            Console.Error.WriteLine("Error decoding file");;
            return 1;
        }
        
        
    }
}