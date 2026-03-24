using System;
using System.IO;
using System.Text.Json;
using System.Threading;

namespace TextFilterApp;

public class AppConfig
{
    public string InputFolder { get; set; } = "Input";
    public string HistoryFolder { get; set; } = "History";
    public string OutputFolder { get; set; } = "Output";
}

public class Program
{
    private static AppConfig _config = new AppConfig();

    public static void Main(string[] args)
    {
        // Load config
        if (File.Exists("appsettings.json"))
        {
            try
            {
                string configText = File.ReadAllText("appsettings.json");
                _config = JsonSerializer.Deserialize<AppConfig>(configText) ?? new AppConfig();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error loading appsettings.json: {ex.Message}");
            }
        }
        else
        {
            Console.WriteLine("appsettings.json not found, using default folders.");
        }

        // Ensure directories exist
        Directory.CreateDirectory(_config.InputFolder);
        Directory.CreateDirectory(_config.HistoryFolder);
        Directory.CreateDirectory(_config.OutputFolder);

        Console.WriteLine($"Watching for new files in '{Path.GetFullPath(_config.InputFolder)}'...");
        Console.WriteLine($"Processed files will be moved to '{Path.GetFullPath(_config.HistoryFolder)}'.");
        Console.WriteLine($"Results will be saved to '{Path.GetFullPath(_config.OutputFolder)}'.");

        // App run looping to wait the file
        using FileSystemWatcher watcher = new FileSystemWatcher(_config.InputFolder);
        watcher.NotifyFilter = NotifyFilters.FileName | NotifyFilters.LastWrite;
        
        watcher.Created += OnFileCreated;
        watcher.EnableRaisingEvents = true;

        Console.WriteLine("\n[Press Enter to exit the application]");
        Console.ReadLine();
    }

    private static void OnFileCreated(object sender, FileSystemEventArgs e)
    {
        Console.WriteLine($"\nFile creation detected: {e.FullPath}");
        ProcessFile(e.FullPath);
    }

    private static void ProcessFile(string filePath)
    {
        // Read file in specific folder
        string? inputText = null;
        int retries = 10;
        while (retries > 0)
        {
            try
            {
                inputText = File.ReadAllText(filePath);
                break;
            }
            catch (IOException)
            {
                Thread.Sleep(500); // wait and retry
                retries--;
            }
        }

        if (inputText == null)
        {
            Console.WriteLine($"Error: Could not read file {filePath} after multiple attempts. It might be locked by another process.");
            return;
        }

        try
        {
            var filters = new ITextFilter[]
            {
                new VowelInMiddleFilter(),
                new LengthLessThanThreeFilter(),
                new ContainsLetterTFilter()
            };

            var processor = new TextProcessor(filters);
            string resultText = processor.Process(inputText);

            // Generate output to file = originalname-result (also display in the console)
            string fileNameWithoutExt = Path.GetFileNameWithoutExtension(filePath);
            string ext = Path.GetExtension(filePath);
            string resultFileName = $"{fileNameWithoutExt}-result{ext}";
            string resultFilePath = Path.Combine(_config.OutputFolder, resultFileName);

            File.WriteAllText(resultFilePath, resultText);

            Console.WriteLine($"Output written to: {resultFilePath}");
            Console.WriteLine("----------------Filtered Text----------------");
            Console.WriteLine(resultText);
            Console.WriteLine("---------------------------------------------");

            // Read complete move to History folder
            string historyFilePath = Path.Combine(_config.HistoryFolder, Path.GetFileName(filePath));
            if (File.Exists(historyFilePath))
            {
                // In case of duplicate file names in history
                historyFilePath = Path.Combine(_config.HistoryFolder, $"{fileNameWithoutExt}_{DateTime.Now.Ticks}{ext}");
            }
            
            int moveRetries = 10;
            while (moveRetries > 0)
            {
                try
                {
                    File.Move(filePath, historyFilePath);
                    break;
                }
                catch (IOException)
                {
                    Thread.Sleep(500);
                    moveRetries--;
                }
            }

            Console.WriteLine($"Original file moved to History: {historyFilePath}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"An error occurred processing the file: {ex.Message}");
        }
    }
}
