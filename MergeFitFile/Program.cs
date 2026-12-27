using Avalonia;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace MergeFitFile;

class Program
{
    // Initialization code. Don't use any Avalonia, third-party APIs or any
    // SynchronizationContext-reliant code before AppMain is called: things aren't initialized
    // yet and stuff might break.
    [STAThread]
    public static async Task<int> Main(string[] arguments) { 
        /*
         * -b "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/FIT Files/Cycling/IndoorCycling/2026-08-27-17-15-43.fit"
           -v "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/FIT Files/Cycling/VirtualActivity/activity_export_fit_260827223535-sz5d6x2k.fit"
           -o "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/Desktop/Output.fit"
         */
        if(arguments.Length == 0) {  
            ShowHelp();
            return 1; 
        }
        else
        {
            string bike = string.Empty; 
            List<string> virt = new List<string>();
            string outputFile = string.Empty;
            bool showGui = false; 
            #region -- Parse Arguments -- 
            for (int i = 0; i < arguments.Length; i++)
            {
                switch (arguments[i].ToLower())
                {
                    case "--bike":
                    case "-b":
                        bike = arguments[++i];
                        break;
                    case "--virtual":
                    case "-v":
                        for (var index = ++i; index < arguments.Length; index++)
                        {
                            if (arguments[index].StartsWith("-")) break;
                            virt.Add(arguments[index]);
                        }

                        break;
                    case "--output":
                    case "-o":
                        outputFile = arguments[++i];
                        break;
                    case "--gui": 
                    case "-g":
                            showGui = true;
                            break; 
                    case "--help":
                    case "-h": 
                        ShowHelp();
                        break;
                }
            }
            #endregion

            if (showGui)
            {
                BuildAvaloniaApp()
                    .StartWithClassicDesktopLifetime(arguments);
                return 0; 
            }

            #region -- Check Aguments -- 
            if (string.IsNullOrEmpty(bike) || (!virt.Any()) || string.IsNullOrEmpty(outputFile))
            {
                ShowHelp();
                return 1; 
            }

            var notFoundFile = new List<string>();

            if (!File.Exists(bike)) notFoundFile.Add(bike);
            foreach (var file in virt)
                if (!File.Exists(file))
                    notFoundFile.Add(file);

            if (notFoundFile.Any())
            {
                foreach (var se in notFoundFile)
                {
                    Console.WriteLine($"{se} not found");
                }

                return 1;
            }
            #endregion 

            var service = new MergeFileService();
            service.ConsoleMessage += (sender, message) => { Console.WriteLine(message); };
            service.ConsoleErrorMessage += (sender, message) => { Console.Error.WriteLine(message); };

            await service.MergeFiles(bike, virt, outputFile); 
        }

        return 0; 
    }

    static void ShowHelp()
    {
        Console.WriteLine("MergeFitFile"); 
        Console.WriteLine(" --bike <bike file>          File from bike computer");
        Console.WriteLine(" --virtual <file> [<file>...] One or more virtual platform files");
        Console.WriteLine(" --output <file>              Output merged FIT file");
        Console.WriteLine(" --gui                       Show GUI form");
        Environment.Exit(1); 
    }

    // Avalonia configuration, don't remove; also used by visual designer.
    public static AppBuilder BuildAvaloniaApp()
        => AppBuilder.Configure<App>()
            .UsePlatformDetect()
#if DEBUG
            .WithDeveloperTools()
#endif
            .WithInterFont()
            .LogToTrace();
}
