using System.Runtime.InteropServices;
using FitFileModifierLibrary;
using Dynastream.Fit;
using File = System.IO.File;

namespace MoveActivity
{
    public class MoveActivityProgram
    {
        public static int Main(string[] args)
        {
            string inputFolder = ""; 
            string outputFolder = "";
            bool bolVerbose = false; 
            for(var a = 0; a < args.Length; a++)
            {
                switch(args[a])
                {
                    case "--input":
                        inputFolder = args[++a];
                        break;
                    case "--output":
                        outputFolder = args[++a];
                        break; 
                    case "--verbose":
                        bolVerbose = true;
                        break; 
                }
            }
            

            if(string.IsNullOrEmpty(inputFolder) || string.IsNullOrEmpty(outputFolder))
            {
                Console.WriteLine(" --input <folder>       Input Folder");
                Console.WriteLine(" --output <folder>      Output Folder");
                Console.WriteLine(" --verbose              Verbose Output"); 
                return -1; 
            }

            if(!Directory.Exists(inputFolder))
            {
                Console.WriteLine("Folder Not Found");
                return -1; 
            }

            Console.WriteLine($"Input Folder: {inputFolder}");
            Console.WriteLine($"Output Folder: {outputFolder}");
            
            var inputFiles = Directory.GetFiles(inputFolder);
            foreach(var f in inputFiles)
            {
                
                Console.WriteLine(f);
                FileInfo fileInfo = new FileInfo(f);

                if (!fileInfo.Name.StartsWith(".") && fileInfo.Name.ToLower().EndsWith(".fit"))
                {

                    FileStream fitStream = new FileStream(f, FileMode.Open);
                    var sports = FitFileLibrary.GetSportAndSubSport(fitStream);
                    fitStream.Close(); 
                    
                    string sport = sports.sport.ToString();
                    string subSport = sports.subSport.ToString();
                    Console.WriteLine($"\t{sport} {subSport}");

                    var outputSportFolder = GetPathByOS(outputFolder, sport);
                    var directoryExists = Directory.Exists(outputSportFolder);
                    Console.WriteLine($"\t{outputSportFolder} Exists: {directoryExists}"); 
                    if (!Directory.Exists(outputSportFolder))
                    {
                        Console.WriteLine($"\tCreating {outputSportFolder}"); 
                        Directory.CreateDirectory(outputSportFolder);
                        
                    }

                    if (sports.subSport == SubSport.Generic)
                    {
                        var output = GetPathByOS(outputSportFolder, fileInfo.Name); //  $"{outputSportFolder}/{fileInfo.Name}";
                        Console.WriteLine($"\tMoving {f} to {output}"); 
                        File.Move(f, output, true);

                    }
                    else
                    {
                        var outputSubSport = GetPathByOS(outputSportFolder, subSport); //  $"{outputSportFolder}/{subSport}";
                        var subSportExists = Directory.Exists(outputSubSport);
                        Console.WriteLine($"\t{outputSubSport} Exists: {subSportExists}");
                        if (!subSportExists)
                        {
                            Console.WriteLine($"\tCreating {outputSubSport}"); 
                            Directory.CreateDirectory(outputSubSport);
                        }

                        var outputFile = GetPathByOS(outputSubSport, fileInfo.Name);  //  $"{outputSubSport}/{fileInfo.Name}";
                        Console.WriteLine($"\tMoving {outputFile}"); 
                        File.Move(f, outputFile, true);
                    }
                }
                else
                {
                    if (bolVerbose)
                    {
                        Console.WriteLine("Does not match {f}"); 
                    }
                    //File.Delete(fileInfo.FullName);
                    //Console.WriteLine($"\tDeleted {fileInfo.FullName}"); 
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
    }
}
