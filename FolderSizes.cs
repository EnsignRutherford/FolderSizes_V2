using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using CsvHelper;
using CsvHelper.Configuration;
using System.Globalization;

namespace FolderSizes
{
    class Program
    {
        static async Task Main(string[] args)
        {
            try
            {
                var options = ParseArguments(args);
                
                if (options.ShowHelp)
                {
                    ShowHelp();
                    return;
                }

                if (!Directory.Exists(options.Path))
                {
                    Console.WriteLine($"ERROR: Path not found: {options.Path}");
                    return;
                }

                var analyzer = new FolderAnalyzer(options);
                var results = await analyzer.AnalyzeFoldersAsync();

                if (results.Count == 0)
                {
                    Console.WriteLine("No subfolders found.");
                    return;
                }

                // Sort results
                results = options.Sort switch
                {
                    "size" => results.OrderByDescending(r => r.Size).ToList(),
                    _ => results.OrderBy(r => r.Name).ToList()
                };

                // Export options
                if (!string.IsNullOrEmpty(options.ExportCsv))
                {
                    ExportToCsv(results, options.ExportCsv);
                }

                if (!string.IsNullOrEmpty(options.ExportJson))
                {
                    ExportToJson(results, options.ExportJson);
                }

                // Display results
                DisplayResults(results, options);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ERROR: {ex.Message}");
                Environment.Exit(1);
            }
        }

        private static CommandLineOptions ParseArguments(string[] args)
        {
            var options = new CommandLineOptions
            {
                Sort = "name",
                Path = Directory.GetCurrentDirectory(),
                Depth = -1,
                ShowHelp = false,
                ShowBytes = false
            };

            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i].ToLower();

                if (arg == "--help" || arg == "-help")
                {
                    options.ShowHelp = true;
                }
                else if (arg == "--bytes" || arg == "-bytes")
                {
                    options.ShowBytes = true;
                }
                else if (arg == "--sort" && i + 1 < args.Length)
                {
                    options.Sort = args[++i].ToLower();
                }
                else if (arg.StartsWith("--sort="))
                {
                    options.Sort = arg.Substring(7).ToLower();
                }
                else if (arg == "--path" && i + 1 < args.Length)
                {
                    options.Path = args[++i];
                }
                else if (arg.StartsWith("--path="))
                {
                    options.Path = arg.Substring(7);
                }
                else if (arg == "--depth" && i + 1 < args.Length)
                {
                    if (int.TryParse(args[++i], out int depth))
                        options.Depth = depth;
                }
                else if (arg.StartsWith("--depth="))
                {
                    if (int.TryParse(arg.Substring(8), out int depth))
                        options.Depth = depth;
                }
                else if (arg.StartsWith("--csv="))
                {
                    options.ExportCsv = arg.Substring(6);
                }
                else if (arg.StartsWith("--json="))
                {
                    options.ExportJson = arg.Substring(7);
                }
                else if (arg == "name" || arg == "size")
                {
                    options.Sort = arg;
                }
                else if (Directory.Exists(arg) && options.Path == Directory.GetCurrentDirectory())
                {
                    options.Path = arg;
                }
            }

            return options;
        }

        private static void DisplayResults(List<FolderInfo> results, CommandLineOptions options)
        {
            // Calculate column widths
            int maxName = Math.Max(results.Max(r => r.Name.Length), "Folder Name".Length) + 4;
            int maxSize = Math.Max(
                results.Max(r => FormatSize(r.Size ?? 0, options.ShowBytes).Length),
                "Total Size".Length
            ) + 2;

            string header1 = "Folder Name".PadRight(maxName);
            string header2 = "Total Size".PadLeft(maxSize);
            string underline = new string('-', maxName + maxSize);

            Console.WriteLine();
            Console.WriteLine($"{header1}{header2}");
            Console.WriteLine(underline);

            // Display rows
            foreach (var folder in results)
            {
                string name = folder.Name.PadRight(maxName);
                string size = FormatSize(folder.Size ?? 0, options.ShowBytes).PadLeft(maxSize);
                Console.WriteLine($"{name}{size}");
            }

            // Summary statistics
            Console.WriteLine(underline);

            long totalSize = results.Where(r => r.Size.HasValue).Sum(r => r.Size!.Value);
            int accessibleCount = results.Count(r => r.Size.HasValue);
            double avgSize = accessibleCount > 0 ? totalSize / (double)accessibleCount : 0;

            if (options.ShowBytes)
            {
                Console.WriteLine($"Total: {totalSize:N0}");
                Console.WriteLine($"Folders: {accessibleCount} | Average: {avgSize:N0}");
            }
            else
            {
                Console.WriteLine($"Total: {FormatByteSize(totalSize)}");
                Console.WriteLine($"Folders: {accessibleCount} | Average: {FormatByteSize((long)avgSize)}");
            }
            Console.WriteLine();
        }

        private static string FormatSize(long bytes, bool showBytes)
        {
            if (showBytes)
                return bytes.ToString("N0");
            
            return FormatByteSize(bytes);
        }

        private static string FormatByteSize(long bytes)
        {
            if (bytes == 0) return "0 B";

            string[] units = { "B", "KB", "MB", "GB", "TB" };
            double size = bytes;
            int unitIndex = 0;

            while (size >= 1024 && unitIndex < units.Length - 1)
            {
                size /= 1024;
                unitIndex++;
            }

            return $"{size:N2} {units[unitIndex]}";
        }

        private static void ExportToCsv(List<FolderInfo> results, string filePath)
        {
            try
            {
                var config = new CsvConfiguration(CultureInfo.InvariantCulture);
                using (var writer = new StreamWriter(filePath))
                using (var csv = new CsvWriter(writer, config))
                {
                    csv.WriteRecords(results);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not export CSV: {ex.Message}");
            }
        }

        private static void ExportToJson(List<FolderInfo> results, string filePath)
        {
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = true };
                string json = JsonSerializer.Serialize(results, options);
                File.WriteAllText(filePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Warning: Could not export JSON: {ex.Message}");
            }
        }

        private static void ShowHelp()
        {
            Console.WriteLine(@"FolderSizes
Displays the sizes of subfolders in a directory.
Copyright (C) 2026 by Russ Le Blang

FOLDERSIZES [--SORT name|size] [--PATH folder] [--DEPTH n] [--CSV=file] [--JSON=file] [--BYTES]

  --HELP              Displays this help message.
  --SORT name|size    Sorts output by folder name or size. Default is name.
  --PATH folder       Specifies the folder to scan. Default is the current directory.
  --DEPTH n           Limits recursion depth. Default is unlimited.
  --CSV=file          Exports results to a CSV file.
  --JSON=file         Exports results to a JSON file.
  --BYTES             Shows sizes in raw bytes instead of human-readable format.

Shorthand Syntax:
  name or size        Can be used without --SORT prefix (e.g., ""foldersizes size"").
  folder path         Can be used without --PATH prefix (e.g., ""foldersizes C:\Data"").
                      Combine both: ""foldersizes size C:\Data""

Examples:
  FOLDERSIZES
  FOLDERSIZES size
  FOLDERSIZES name
  FOLDERSIZES C:\Data
  FOLDERSIZES size C:\Data
  FOLDERSIZES --SORT size
  FOLDERSIZES --PATH ""E:\PC\PC Games""
  FOLDERSIZES --DEPTH 1
  FOLDERSIZES --CSV=output.csv
  FOLDERSIZES --BYTES
");
        }
    }

    class CommandLineOptions
    {
        public string Sort { get; set; } = "name";
        public string Path { get; set; } = "";
        public int Depth { get; set; } = -1;
        public string? ExportCsv { get; set; }
        public string? ExportJson { get; set; }
        public bool ShowHelp { get; set; }
        public bool ShowBytes { get; set; }
    }

    class FolderInfo
    {
        public string Name { get; set; } = "";
        public long? Size { get; set; }

        public FolderInfo() { }

        public FolderInfo(string name, long? size)
        {
            Name = name;
            Size = size;
        }
    }

    class FolderAnalyzer
    {
        private readonly CommandLineOptions _options;

        public FolderAnalyzer(CommandLineOptions options)
        {
            _options = options;
        }

        public async Task<List<FolderInfo>> AnalyzeFoldersAsync()
        {
            var results = new List<FolderInfo>();
            var dirInfo = new DirectoryInfo(_options.Path);

            try
            {
                var subfolders = dirInfo.EnumerateDirectories();
                var tasks = new List<Task<FolderInfo>>();

                foreach (var folder in subfolders)
                {
                    tasks.Add(Task.Run(() => AnalyzeFolderAsync(folder)));
                }

                var folderResults = await Task.WhenAll(tasks);
                results.AddRange(folderResults);
            }
            catch (UnauthorizedAccessException)
            {
                // Ignore access denied errors
            }

            return results;
        }

        private async Task<FolderInfo> AnalyzeFolderAsync(DirectoryInfo folder)
        {
            return await Task.Run(() =>
            {
                try
                {
                    long? size = CalculateFolderSize(folder);
                    return new FolderInfo(folder.Name, size);
                }
                catch
                {
                    return new FolderInfo(folder.Name, null);
                }
            });
        }

        private long? CalculateFolderSize(DirectoryInfo folder)
        {
            try
            {
                long totalSize = 0;

                try
                {
                    var files = folder.EnumerateFiles("*", GetSearchOption());
                    totalSize = files.AsParallel().Sum(f => f.Length);
                }
                catch (UnauthorizedAccessException)
                {
                    try
                    {
                        var files = folder.EnumerateFiles();
                        totalSize = files.Sum(f => f.Length);
                    }
                    catch
                    {
                        return null;
                    }
                }

                return totalSize;
            }
            catch
            {
                return null;
            }
        }

        private SearchOption GetSearchOption()
        {
            return _options.Depth < 0 ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
        }
    }
}
