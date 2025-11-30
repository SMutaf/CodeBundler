// FileFilterService.cs
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Code_Bundler
{
    public class FileFilterService
    {
        private readonly HashSet<string> _systemGeneratedExtensions = new HashSet<string>
        {
            ".g.cs",
            ".designer.cs",
            ".g.i.cs",
            ".AssemblyInfo.cs",
            ".resources",
            ".resx",
            ".cache",
            ".pdb",
            ".dll",
            ".exe",
            ".obj",
            ".bin"
        };

        private readonly HashSet<string> _razorSystemPatterns = new HashSet<string>
        {
            ".razor.g.cs",
            ".razor.css",
            ".razor.rz.scp",
            ".cshtml.g.cs",
            ".razor.g.i.cs" 
        };

        private readonly HashSet<string> _systemFolders = new HashSet<string>
        {
            "bin",
            "obj",
            ".vs",
            ".vscode",
            "packages",
            "node_modules",
            ".git",
            ".svn",
            "Debug",
            "Release",
            "TestResults" 
        };

        private bool IsInSystemFolder(string directoryPath)
        {
            if (string.IsNullOrEmpty(directoryPath))
                return false;

            string[] pathParts = directoryPath.Split(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar);
            return pathParts.Any(part => _systemFolders.Contains(part.ToLower()));
        }

        private bool IsSystemGeneratedFile(string fileName)
        {
            string lowerFileName = fileName.ToLower();

            if (lowerFileName.StartsWith("assemblyinfo.") ||
                lowerFileName.StartsWith("globalassemblyinfo.") ||
                lowerFileName.StartsWith("temporarygeneratedfile_") ||
                lowerFileName.Contains(".designer.") ||
                lowerFileName.Contains(".g.") ||
                lowerFileName.EndsWith(".cache") || 
                lowerFileName.EndsWith(".tmp"))
            {
                return true;
            }

            foreach (var sysExt in _systemGeneratedExtensions)
            {
                if (lowerFileName.EndsWith(sysExt.ToLower()))
                    return true;
            }

            return false;
        }

        private bool IsRazorSystemFile(string fileName)
        {
            string lowerFileName = fileName.ToLower();
            return _razorSystemPatterns.Any(pattern => lowerFileName.EndsWith(pattern.ToLower()));
        }

        public bool IsUserCodeFile(string filePath)
        {
            string fileName = Path.GetFileName(filePath);
            string directoryName = Path.GetDirectoryName(filePath);

            if (IsInSystemFolder(directoryName)) return false;
            if (IsSystemGeneratedFile(fileName)) return false;
            if (IsRazorSystemFile(fileName)) return false;

            try
            {
                FileInfo fileInfo = new FileInfo(filePath);
                if (fileInfo.Length < 10) return false; 
            }
            catch
            {
                return false;
            }

            return true;
        }
    }
}