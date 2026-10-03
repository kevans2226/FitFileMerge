using System.Runtime.InteropServices;
using FitFileModifierLibrary;
using File = System.IO.File;
using Dynastream.Fit;
using MoveActivity.Data;
using MoveActivity.Data.Model;

namespace MoveActivity
{
    public class MoveActivityProgram
    {
        public static int Main(string[] args)
        {

            string inputFolder = ""; 
            string outputFolder = "";
            string inputFile = "";
            bool bolVerbose = false; 
            
#if DEBUG
            AppDbContext.FileName =
                "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/FIT Files/FitFile.db";
            // inputFolder = "/tmp/FIT";
            outputFolder = "/Users/keithevans/Library/Mobile Documents/com~apple~CloudDocs/FIT Files";
#endif
            for(var a = 0; a < args.Length; a++)
            {
                switch(args[a])
                {
                    case "-i":
                    case "--input":
                        inputFolder = args[++a];
                        break;
                    case "-o":
                    case "--output":
                        outputFolder = args[++a];
                        break;
                    case "-if":
                    case "--inputfile":
                        inputFile = args[++a];
                        break; 
                    case "-db":
                    case "--database":
                        AppDbContext.FileName = args[++a];
                        break; 
                    case "--verbose":
                        bolVerbose = true;
                        break; 
                }
            }
            

            #region -- Help Section -- 
            if((string.IsNullOrEmpty(inputFolder) && string.IsNullOrEmpty(inputFile)) || string.IsNullOrEmpty(outputFolder))
            {
                Console.WriteLine(" --input <folder>       Input Folder");
                Console.WriteLine(" --inputfile <file>     Input File");
                Console.WriteLine(" --output <folder>      Output Folder");
                Console.WriteLine(" --verbose              Verbose Output"); 
                return -1; 
            }
            #endregion 
#region -- Code Section --

ExecuteCode(inputFolder, inputFile, outputFolder, bolVerbose);  
#endregion 
            return 0; 
        }

        private static int ExecuteCode(string inputFolder, string inputFile, string outputFolder, bool bolVerbose)
        {
            string[] inputFiles = new string[] { }; 
            
            if (!string.IsNullOrEmpty(inputFolder))
            {
                if (!Directory.Exists(inputFolder))
                {
                    Console.WriteLine("Folder Not Found {inputFolder}");
                    return -1;
                }
                Console.WriteLine($"Input Folder: {inputFolder}");
                inputFiles = Directory.GetFiles(inputFolder);
            }
            else
            {
                if (!File.Exists(inputFile))
                {
                    Console.WriteLine($"File not found: {inputFile}");
                    return -1; 
                }

                inputFiles = new string[] { inputFile }; 
            }
            
            Console.WriteLine($"Output Folder: {outputFolder}");
            
            
            foreach(var f in inputFiles)
            {
                
                Console.WriteLine(f);
                FileInfo fileInfo = new FileInfo(f);

                if (!fileInfo.Name.StartsWith(".") && fileInfo.Name.ToLower().EndsWith(".fit"))
                {
                    // Get Activity Information. 
                    FileStream fitStream = new FileStream(f, FileMode.Open);
                    var activity = FitFileLibrary.GetActivityInformation(fitStream);
                    fitStream.Close(); 
                    
                    // Get the sport and sub sport. 
                    string sport = activity.Sport.ToString();
                    string subSport = activity.SubSport?.ToString();
                    
                    Console.WriteLine($"\t{sport} {subSport}");

                    var outputSportFolder = GetPathByOS(outputFolder, sport);
                    var directoryExists = Directory.Exists(outputSportFolder);
                    
                    Console.WriteLine($"\t{outputSportFolder} Exists: {directoryExists}"); 
                    if (!Directory.Exists(outputSportFolder))
                    {
                        // Create the foler if it doesn't exist
                        Console.WriteLine($"\tCreating {outputSportFolder}"); 
                        Directory.CreateDirectory(outputSportFolder);
                    }

                    var record = Record.Create(activity);
                    record.FileName = fileInfo.Name;

                    var output = ""; 
                    if (activity.SubSport == SubSport.Generic)
                    {
                        // If no sub sport just write to the sport directory
                        output = GetPathByOS(outputSportFolder, fileInfo.Name); //  $"{outputSportFolder}/{fileInfo.Name}";
                    }
                    else
                    {
                        var outputSubSport = GetPathByOS(outputSportFolder, subSport); //  $"{outputSportFolder}/{subSport}";
                        var subSportExists = Directory.Exists(outputSubSport);
                        Console.WriteLine($"\t{outputSubSport} Exists: {subSportExists}");
                        if (!subSportExists)
                        {
                            // Create the sub sport folder. 
                            Console.WriteLine($"\tCreating {outputSubSport}"); 
                            Directory.CreateDirectory(outputSubSport);
                        }

                        output = GetPathByOS(outputSubSport, fileInfo.Name);  //  $"{outputSubSport}/{fileInfo.Name}";
                    }
                    Console.WriteLine($"\tMoving {f} to {output}"); 
                    File.Move(f, output, true);
                    
                    if (!string.IsNullOrEmpty(AppDbContext.FileName))
                    {
                        WriteToDatabase(record);
                    }

                    Console.WriteLine($"\tMoved {f} to {output}");
                }
                else
                {
                    if (bolVerbose)
                    {
                        Console.WriteLine("Does not match {f}"); 
                    }
                }

                
            }
            
            return 0; 
        }
        private static string GetPathByOS(string basePath, string subFolder)
        {
            var path = ""; 
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                path = $"{basePath}\\{subFolder}"; 
            }
            else
            {
                path = $"{basePath}/{subFolder}"; 
            }

            return path; 
        }

        private static void WriteToDatabase(Record activity)
        {
            var db = new AppDbContext();
            db.Database.EnsureCreated();
            var rec = db.Records.FirstOrDefault(r => r.FileName == activity.FileName);
            if (rec != null)
            {
                // Remove the old record if it exists 
                db.Records.Remove(rec); 
                db.SaveChanges();
            }
            db.Records.Add(activity); 
            db.SaveChanges();
            Console.WriteLine($"\t{activity.FileName} saved to the database");
        }
    }
}
