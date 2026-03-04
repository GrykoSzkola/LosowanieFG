using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LosowanieFG.Models
{
    internal static class FileService
    {
        private static string ClassesFolder => Path.Combine(FileSystem.AppDataDirectory, "Classes");

        static FileService()
        {
            if (!Directory.Exists(ClassesFolder))
                Directory.CreateDirectory(ClassesFolder);
        }

        public static void SaveClass(Class cls)
        {
            string filePath = Path.Combine(ClassesFolder, $"{cls.ClassName}.txt");
            using var writer = new StreamWriter(filePath);
            writer.WriteLine(cls.ClassName);
            foreach (var student in cls.Students)
            {
                writer.WriteLine($"{student.Id},{student.Name},{student.IsPresent}");
            }
            writer.WriteLine("====="); 
            var queueList = string.Join(",", cls.RecentDrawQueue);
            writer.WriteLine($"recentQ:{queueList}");
        }


        public static List<Class> LoadAllClasses()
        {
            var classes = new List<Class>();
            var files = Directory.GetFiles(ClassesFolder, "*.txt");
            foreach (var file in files)
            {
                var cls = LoadClass(file);
                if (cls != null)
                    classes.Add(cls);
            }
            return classes;
        }

        private static Class LoadClass(string filePath)
        {
            try
            {
                var lines = File.ReadAllLines(filePath);
                if (lines.Length == 0) return null;

                var cls = new Class { ClassName = lines[0] };
                int i = 1;

                for (; i < lines.Length; i++)
                {
                    if (lines[i] == "=====") break;
                    var parts = lines[i].Split(',');
                    if (parts.Length == 3)
                    {
                        var student = new Student
                        {
                            Id = Guid.Parse(parts[0]),
                            Name = parts[1],
                            IsPresent = bool.Parse(parts[2])
                        };
                        cls.Students.Add(student);
                    }
                }

                if (i + 1 < lines.Length && lines[i + 1].StartsWith("recentQ:"))
                {
                    var queuePart = lines[i + 1].Substring("recentQ:".Length);
                    if (!string.IsNullOrEmpty(queuePart))
                    {
                        var guids = queuePart.Split(',', StringSplitOptions.RemoveEmptyEntries)
                                              .Select(Guid.Parse);
                        foreach (var guid in guids)
                            cls.RecentDrawQueue.Enqueue(guid);
                    }
                }
                return cls;
            }
            catch
            {
                return null; 
            }
        }


        public static void DeleteClassFile(string className)
        {
            string filePath = Path.Combine(ClassesFolder, $"{className}.txt");
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}
