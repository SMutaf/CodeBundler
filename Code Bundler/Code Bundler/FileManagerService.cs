// FileManagerService.cs
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Code_Bundler
{
    public class FileManagerService
    {
        private readonly FileFilterService _filterService = new FileFilterService();

        public List<string> GetUserFileExtensions(string rootPath, bool includeSubfolders)
        {
            try
            {
                var searchOption = includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
                return Directory.GetFiles(rootPath, "*.*", searchOption)
                                .Where(_filterService.IsUserCodeFile)
                                .Select(file => Path.GetExtension(file).ToLower())
                                .Where(ext => !string.IsNullOrWhiteSpace(ext)) 
                                .Distinct()
                                .OrderBy(ext => ext)
                                .ToList();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error getting extensions: " + ex.Message);
                return new List<string>();
            }
        }

        public List<string> GetFilteredFiles(string rootPath, List<string> allowedExtensions, bool includeSubfolders)
        {
            var searchOption = includeSubfolders ? SearchOption.AllDirectories : SearchOption.TopDirectoryOnly;
            return Directory.GetFiles(rootPath, "*.*", searchOption)
                            .Where(file => allowedExtensions.Contains(Path.GetExtension(file).ToLower()) && _filterService.IsUserCodeFile(file)) 
                            .OrderBy(f => f) 
                            .ToList();
        }

        public void MergeFiles(string sourceFolder, string outputPath, List<string> files)
        {
            using (StreamWriter writer = new StreamWriter(outputPath, false))
            {
                writer.WriteLine($"// Generated on: {DateTime.Now}");
                writer.WriteLine($"// Total files: {files.Count}");
                writer.WriteLine($"// Source folder: {sourceFolder}");
                writer.WriteLine();

                foreach (string file in files)
                {
                    string relativePath = Path.GetRelativePath(sourceFolder, file);
                    writer.WriteLine($"----- {relativePath} -----");

                    try
                    {
                        string content = File.ReadAllText(file);
 
                        if (content.Trim().Length < 10)
                        {
                            writer.WriteLine("// Warning: This file appears to be empty or system-generated");
                        }
                        writer.WriteLine(content);
                    }
                    catch (Exception fileEx)
                    {
                        writer.WriteLine($"// Error reading file: {fileEx.Message}");
                    }
                    writer.WriteLine();
                }
            }
        }
    }
}