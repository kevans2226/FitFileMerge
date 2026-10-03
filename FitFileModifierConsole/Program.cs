using FitFileModifierLibrary;
using Dynastream.Fit;
using System.Text.RegularExpressions;
using System.IO; 
namespace FitFileModifierConsole
{
    public class FitFileModifierConsole
    {
        public static int Main(string[] args)
        {
            if(args.Length == 2)
            {
                var fileName = args[0];
                if(!System.IO.File.Exists(fileName))
                {
                    Console.WriteLine($"File does not exist {fileName}");
                    return 134;
                }

                var outputFileName = args[1];
                FileStream fitStream = new FileStream(fileName, FileMode.Open);
                try { 
                    var sport = FitFileLibrary.GetActivity(fitStream);
                    fitStream.Close();
                    MemoryStream outputStream = null;

                    Console.WriteLine($"Sport is {sport.ToString()}");

                    if (sport == Sport.Multisport)
                    {
                        #region -- Multi Sport -- 
                        try
                        {
                            Console.WriteLine("Executing Wahoo Fix");
                            FileStream wahooStream = new FileStream(fileName, FileMode.Open);
                            FitFileLibrary fitFileLibrary = new FitFileLibrary();
                            outputStream = fitFileLibrary.FixWahooMultiSport(wahooStream).Result;
                        }
                        catch(Exception ex)
                        {
                            Console.WriteLine($"Error WahooFix {ex.Message}");
                            return -1;
                        }
                        #endregion
                    }

                    if (outputStream != null)
                    {
                        
                        outputStream.Seek(0, SeekOrigin.Begin);
                        FileStream fileStream = new FileStream(outputFileName, FileMode.Create);
                        outputStream.WriteTo(fileStream);
                        fileStream.Close();
                        outputStream.Close();
                        Console.WriteLine($"Wrote New File {outputFileName}");

                        return 0;
                    }
                    else return -1;
                }
                catch(Exception ex) { 
                    if(ex.Message.Contains("Expected FIT File Type: Activity, recieved File Type: Weight")) { 
                        Console.WriteLine("Weight File"); 
                        System.IO.File.Move(fileName, outputFileName); 
                        return 0; 
                    }

                    return -1;
                }
            }
            else
            {
                Console.WriteLine("Usage:");
                Console.WriteLine(" FitFileModifier <file> <output file>");
                return 1;
            }
        }
    
        public static int Main2(string[] args) { 
            
            string garminFile = "/Volumes/fit/Cycling/IndoorCycling/2024-11-29-07-36-58.fit";
            FileStream fsGarmin = new FileStream(garminFile, FileMode.Open); 

            FitDecoder fitGarmin = new FitDecoder(fsGarmin, Dynastream.Fit.File.Activity);
            fitGarmin.Decode(); 

            var records = fitGarmin.Messages.Records; 
            var laps = fitGarmin.Messages.Laps; 

            var fields = laps.First().Fields;
            foreach(var f in fields) { 
                Console.WriteLine($"{f.GetName()}:   {f.GetValue()}");
            }
            return 0;
        }
    }
}
