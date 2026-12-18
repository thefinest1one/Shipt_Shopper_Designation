using System;
using System.Collections.Generic;
using System.IO;

namespace FileManagement
{
    public class FileHandler
    {
        public void CreateFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                using (FileStream fs = File.Create(filePath))
                {
                    // File created
                }
            }
            else
            {
                Console.WriteLine("File already exists.");
            }
        }

        public void WriteToFile(string filePath, string content)
        {
            if (File.Exists(filePath))
            {
                File.WriteAllText(filePath, content);
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }

        public string ReadFromFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                return File.ReadAllText(filePath);
            }
            else
            {
                Console.WriteLine("File does not exist.");
                return string.Empty;
            }
        }

        public void DeleteFile(string filePath)
        {
            if (File.Exists(filePath))
            {
                File.Delete(filePath);
                Console.WriteLine("File deleted.");
            }
            else
            {
                Console.WriteLine("File does not exist.");
            }
        }

        public List<string> ListFilesInDirectory(string directoryPath)
        {
            List<string> filesList = new List<string>();
            if (Directory.Exists(directoryPath))
            {
                filesList.AddRange(Directory.GetFiles(directoryPath));
            }
            else
            {
                Console.WriteLine("Directory does not exist.");
            }
            return filesList;
        }
    }
}
