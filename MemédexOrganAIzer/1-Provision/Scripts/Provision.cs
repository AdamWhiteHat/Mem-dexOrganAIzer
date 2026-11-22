using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms.VisualStyles;
using System.Xml.Linq;
using MemédexOrganAIzer._0_GatherInfo.Models;
using MemédexOrganAIzer._2_ScanFiles;
using Python.Runtime;
using Python.Runtime.Codecs;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MemédexOrganAIzer._1_Provision.Scripts
{
    public class Provision : IDisposable
    {
        public ProductConfiguration Configuration { get; set; }

        private FileInfo requirementsFile;
        private FileInfo imageanalysis_py;
        private FileInfo memeanalyzer_py;
        private FileInfo clipinterrogator_py;
        private FileInfo attributes_txt;
        private FileInfo categories_txt;
        private FileInfo colors_txt;
        private FileInfo emotions_txt;
        private FileInfo memes_txt;
        private FileInfo nouns_txt;
        private FileInfo people_txt;
        private FileInfo popcultureadjectives_txt;
        private FileInfo reactions_txt;

        public Provision(ProductConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void SetupVirtualEnvironment()
        {
            if (!Configuration.PythonExecutable.Exists)
            {
                throw new FileNotFoundException("Python executable not found!", Configuration.PythonExecutable.FullName);
            }

            Utility.ExecuteCommandLine(Configuration.PythonExecutable.FullName, $"-m venv \"{Configuration.PythonVEnv.FullName}\"", Configuration.PythonInstallDirectory.FullName);
        }

        public void SetEnvironmentVariables()
        {
            if (!Configuration.PythonVEnv.Exists)
            {
                throw new FileNotFoundException("Python virtual environment path not found!", Configuration.PythonVEnv.FullName);
            }
            if (!Configuration.PythonVEnvSitePackages.Exists)
            {
                throw new FileNotFoundException("Python site-packages path not found!", Configuration.PythonVEnvSitePackages.FullName);
            }

            Runtime.PythonDLL = Configuration.PythonDll.FullName;
            // OR
            //Environment.SetEnvironmentVariable("PYTHONNET_PYDLL", Configuration.PythonDll.FullName);
            //Environment.SetEnvironmentVariable("PYTHONNET_PYEXE", Configuration.PythonExecutable.FullName);

            string newPath = string.Join(";",
                new string[]
                {
                    Configuration.PythonVEnv.FullName,
                    Configuration.PythonVEnvSitePackages.FullName,
                    Configuration.PythonVEnvScripts.FullName,
                    Path.Combine(Configuration.PythonVEnv.FullName, "Lib"),

                    Configuration.PythonInstallDirectory.FullName,
                    Configuration.PythonDLLs.FullName,
                    Path.Combine(Configuration.PythonInstallDirectory.FullName, "Lib")
                }
            );

            // PATH should point to your virtual environment and not to any other python sources.
            //var path = Environment.GetEnvironmentVariable("PATH").TrimEnd(';');
            //path = string.IsNullOrEmpty(path) ? newPath : path + ";" + newPath;
            Environment.SetEnvironmentVariable("PATH", newPath, EnvironmentVariableTarget.Process);

            // PYTHONPATH needs to point to the Lib sub-directory as well as the Lib\site-packages sub-directory.
            Environment.SetEnvironmentVariable("PYTHONPATH", newPath, EnvironmentVariableTarget.Process);

            // PYTHONHOME variable just needs to point to your virtual environment.
            Environment.SetEnvironmentVariable("PYTHONHOME", $"{Configuration.PythonVEnv.FullName}", EnvironmentVariableTarget.Process);

            PythonEngine.PythonPath = Environment.GetEnvironmentVariable("PYTHONPATH", EnvironmentVariableTarget.Process); //Path.Combine(Configuration.PythonInstallDirectory.FullName, "Lib");
            PythonEngine.PythonHome = Environment.GetEnvironmentVariable("PYTHONHOME", EnvironmentVariableTarget.Process);

            Console.WriteLine($"PythonEngine.PythonPath: {PythonEngine.PythonPath}");
            Console.WriteLine($"Runtime.PythonDLL: {Runtime.PythonDLL}");
            //Console.WriteLine($"PYTHONPATH: {Environment.GetEnvironmentVariable("PYTHONPATH", EnvironmentVariableTarget.Process)}");
            //Console.WriteLine($"PYTHONHOME: {Environment.GetEnvironmentVariable("PYTHONHOME", EnvironmentVariableTarget.Process)}");
            Console.WriteLine();
            //Console.WriteLine($"PythonEngine.BuildInfo: {PythonEngine.BuildInfo}");
            //Console.WriteLine($"PythonEngine.Compiler: {PythonEngine.Compiler}");
            //Console.WriteLine($"PythonEngine.Platform: {PythonEngine.Platform}");
            //Console.WriteLine($"PythonEngine.Version: {PythonEngine.Version}");
            //Console.WriteLine("\n---\n");

            //PythonEngine.DebugGIL = true;
        }

        public void InitializePythonRuntime()
        {
            try
            {
                PythonEngine.Initialize();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"{ex}");
                throw;
            }
        }

        public void PipUpgradePip()
        {
            Utility.ExecuteCommandLine(Path.Combine(Configuration.PythonVEnvScripts.FullName, "pip"), $"install --upgrade pip", Configuration.PythonVEnvScripts.FullName);
        }

        public void PipInstallRequirementsTxt()
        {
            requirementsFile = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnv.FullName, "requirements.txt");

            if (Configuration.IsCudaEnabled && Configuration.CudaVersion != CudaVersion.None)
            {
                string fileContents = File.ReadAllText(requirementsFile.FullName);
                fileContents = fileContents.Replace("torch==2.1.2", Configuration.TorchPackageVersion);
                fileContents = fileContents.Replace("torchvision==0.16.2", Configuration.TorchvisionPackageVersion);
                File.WriteAllText(fileContents, requirementsFile.FullName);
            }

            Utility.ExecuteCommandLine(Configuration.PythonExecutable.FullName, $"-m pip install -r \"{requirementsFile.FullName}\"", Configuration.PythonVEnvScripts.FullName);
        }

        public void InstallPythonScripts()
        {
            memeanalyzer_py = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvScripts.FullName, "meme_analyzer.py");
            imageanalysis_py = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvScripts.FullName, "image_analysis.py");
            clipinterrogator_py = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvClipInterrogator.FullName, "clip_interrogator.py");
        }

        public void InstallClassificationFiles()
        {
            if (!Configuration.PythonVEnvDataPath.Exists)
            {
                Directory.EnumerateFiles(Configuration.PythonVEnvDataPath.FullName, "*.txt").ToList().ForEach(f => File.Delete(f));
            }

            attributes_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "attributes.txt");
            categories_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "categories.txt");
            colors_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "colors.txt");
            emotions_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "emotions.txt");
            memes_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "memes.txt");
            nouns_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "nouns.txt");
            people_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "people.txt");
            popcultureadjectives_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "popcultureadjectives.txt");
            reactions_txt = Utility.CreateFileFromAssemblyResource(Configuration.PythonVEnvDataPath.FullName, "reactions.txt");
        }

        public IEnumerable<MemeInformation> CallPythonScript_AnalyzeFolder()
        {
            List<MemeInformation> results = new List<MemeInformation>();
            using (Py.GILState gil = Py.GIL())
            {
                using (PyModule scope = Py.CreateScope())
                {
                    PyObject clip_interrogator_path = new PyString(Configuration.PythonVEnvClipInterrogator.FullName);

                    PyObject device = new PyString("cpu");
                    if (Configuration.IsCudaEnabled)
                    {
                        device = new PyString("cuda");
                    }

                    PyObject low_vram;
                    if (Configuration.UseLessVRAM)
                    {
                        low_vram = PyObject.FromManagedObject(true);
                    }
                    else
                    {
                        low_vram = PyObject.FromManagedObject(false);
                    }

                    {
                        dynamic ma = Py.Import("meme_analyzer");
                        dynamic maClass = ma.MemeAnalyzer(clip_interrogator_path, low_vram, device);

                        foreach (string imageFile in Utility.EnumerateMemeImages(Configuration.MemeFolders))
                        {
                            MemeInformation imageInfo = new MemeInformation(imageFile);

                            using (PyObject image_path = new PyString(imageInfo.ImageFile.FullName))
                            using (PyObject categories = maClass.InvokeMethod("analyze_one", image_path))
                            {
                                if (categories != null)
                                {
                                    PyDict catDict = new PyDict(categories);
                                    Dictionary<string, PyDict> categoriesDictionary = Utility.ToDictionary<string, PyDict>(catDict);

                                    Dictionary<string, Dictionary<string, float>> imageRankings =   new Dictionary<string, Dictionary<string, float>>();
                                    foreach (KeyValuePair<string, PyDict> kvp in categoriesDictionary)
                                    {
                                        string key = kvp.Key;
                                        Dictionary<string, float> value = Utility.ToDictionary<string, float>(kvp.Value);

                                        imageRankings.Add(key, value);
                                    }

                                    imageInfo.ImageRankings = imageRankings;

                                    List<PyDict> dictValues = categoriesDictionary.Values.ToList();
                                    foreach (PyDict dictValue in dictValues)
                                    {
                                        dictValue.Dispose();
                                    }
                                    catDict.Dispose();
                                }
                            }

                            results.Add(imageInfo);
                            yield return imageInfo;
                        }
                    }

                    clip_interrogator_path.Dispose();
                    device.Dispose();
                    low_vram.Dispose();


                }
            }
            yield break;
        }

        public void Dispose()
        {
            Python.Runtime.Runtime.TryCollectingGarbage(3);
            //PythonEngine.Shutdown();
        }
    }
}
