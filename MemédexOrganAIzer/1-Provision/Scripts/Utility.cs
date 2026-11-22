using System;
using System.Collections.Generic;
using System.Configuration;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Resources;
using System.Text;
using System.Threading.Tasks;
using Python.Runtime;

namespace MemédexOrganAIzer._1_Provision.Scripts
{
    public static class Utility
    {
        public static bool ExecuteCommandLine(string executablePath, string arguments, string workingDirectory)
        {
            bool result = false;
            using (Process process = new Process())
            {
                process.StartInfo = new ProcessStartInfo(executablePath, arguments)
                {
                    WorkingDirectory = workingDirectory,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    StandardOutputEncoding = Console.OutputEncoding,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                process.ErrorDataReceived += new DataReceivedEventHandler((sender, e) =>
                {
                    string line = e.Data ?? string.Empty;
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine(line);
                    Console.ResetColor();
                });
                process.OutputDataReceived += new DataReceivedEventHandler((sender, e) =>
                {
                    string line = e.Data ?? string.Empty;
                    Console.WriteLine(line);
                });

                result = process.Start();

                process.BeginErrorReadLine();
                process.BeginOutputReadLine();

                process.WaitForExit();
                process.Close();
            }
            return result;
        }

        public static string ReadAssemblyStringResource(string resourceName)
        {
            Assembly assembly = typeof(Utility).Assembly; //Assembly.GetExecutingAssembly();

            if ((object)assembly == null)
            {
                throw new Exception($"typeof(Utility).Assembly returned null");
            }

            if (string.IsNullOrEmpty(resourceName))
            {
                throw new ArgumentNullException(nameof(resourceName));
            }

            string result = string.Empty;
            result = MemédexOrganAIzer.Properties.Resources.ResourceManager.GetString(resourceName);
            return result;
        }

        public static FileInfo CreateFileFromAssemblyResource(string installPath, string resourceName)
        {
            string fileContents = Utility.ReadAssemblyStringResource(resourceName);

            FileInfo result = new FileInfo(Path.Combine(installPath, resourceName));

            File.WriteAllText(result.FullName, fileContents);
            result.Refresh();

            return result;
        }

        public static IEnumerable<string> EnumerateMemeImages(List<DirectoryInfo> folderCollection)
        {
            foreach (DirectoryInfo folder in folderCollection)
            {
                IEnumerable<string> folderImages = EnumerateImageFiles(folder.FullName);

                foreach (string file in folderImages.OrderBy(s => s))
                {
                    yield return file;
                }
            }
            yield break;
        }

        private static IEnumerable<string> EnumerateImageFiles(string folder)
        {
            foreach (string fileType in EnumerateImageFileTypes())
            {
                foreach (string file in Directory.EnumerateFiles(folder, fileType, SearchOption.AllDirectories))
                {
                    yield return file;
                }
            }
            yield break;
        }

        private static IEnumerable<string> EnumerateImageFileTypes()
        {
            yield return "*.png";
            yield return "*.jpg";
            yield return "*.jpeg";
            yield return "*.gif";
            yield return "*.bmp";
            yield return "*.tiff";
            yield break;
        }

        public static Dictionary<K, V> ToDictionary<K, V>(PyDict pyDict)
        {
            Dictionary<K, V> dict = new Dictionary<K, V>();
            PyIterable dictKeys = pyDict.Keys();
            int index = 0;
            while (index < dictKeys.Length())
            {
                PyObject key = dictKeys[index];
                PyObject value = pyDict[key];

                K _key = key.As<K>();
                V _value = value.As<V>();
                dict.Add(_key, _value);

                key.Dispose();
                value.Dispose();
                index++;
            }
            dictKeys.Dispose();
            return dict;
        }
    }
}
