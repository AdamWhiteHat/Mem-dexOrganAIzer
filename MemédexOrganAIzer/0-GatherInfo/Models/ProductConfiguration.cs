using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Python.Runtime;

namespace MemédexOrganAIzer._0_GatherInfo.Models
{
    /// <summary>
    /// An enum that represents all the CUDA enabled pytorch CUDA versions available 
    /// for the specific torch and torchvision package version we will be installing (2.1.2)
    /// </summary>
    public enum CudaVersion
    {
        None,
        v11_8,
        v12_1
    };

    public class ProductConfiguration
    {
        public ProductConfiguration(DirectoryInfo pythonInstallDirectory, string pythonVirtualEnvironmentName)
        {
            PythonInstallDirectory = pythonInstallDirectory;
            PythonVirtualEnvironmentName = pythonVirtualEnvironmentName;

            if (!PythonInstallDirectory.Exists)
            {
                throw new FileNotFoundException("Python installation path not found!", PythonInstallDirectory.FullName);
            }
            if (string.IsNullOrWhiteSpace(PythonVirtualEnvironmentName))
            {
                throw new ArgumentException("Argument cannot be null, empty or whitespace", nameof(pythonVirtualEnvironmentName));
            }
        }

        /// <summary>
        /// Path to the Python Install Directory
        /// </summary>
        public DirectoryInfo PythonInstallDirectory { get; set; }

        /// <summary>
        /// Name of the Python virtual environment to create
        /// </summary>
        public string PythonVirtualEnvironmentName { get; set; }


        /// <summary>
        /// Runtime.PythonDLL
        /// </summary>
        public FileInfo PythonDll
        {
            get
            {
                if (_pythonDll == null)
                {
                    string found = Directory.EnumerateFiles(PythonInstallDirectory.FullName, "python3*.dll").Reverse().FirstOrDefault();
                    if (found == null)
                    {
                        throw new FileNotFoundException("Python DLL not found!", Path.Combine(PythonInstallDirectory.FullName, "python3?.dll"));
                    }

                    _pythonDll = new FileInfo(found);
                }
                return _pythonDll;
            }
        }
        private FileInfo _pythonDll = null;

        /// <summary>
        /// Path to the Python executable (python.exe) in the Python installation directory.
        /// </summary>
        public FileInfo PythonExecutable
        {
            get
            {
                if (_pythonExecutable == null)
                {
                    _pythonExecutable = new FileInfo(Path.Combine(PythonInstallDirectory.FullName, "python.exe"));
                    if (!_pythonExecutable.Exists)
                    {
                        throw new FileNotFoundException("Python EXE not found!", _pythonExecutable.FullName);
                    }
                }
                return _pythonExecutable;
            }
        }
        private FileInfo _pythonExecutable = null;

        /// <summary>
        /// Path to the DLLs directory in the Python installation directory
        /// </summary>
        public DirectoryInfo PythonDLLs
        {
            get
            {
                if (_pythonDLLs == null)
                {
                    _pythonDLLs = new DirectoryInfo(Path.Combine(PythonInstallDirectory.FullName, "DLLs"));
                }
                return _pythonDLLs;
            }
        }
        private DirectoryInfo _pythonDLLs = null;

        /// <summary>
        /// Path to virtual environment for this project.
        /// </summary>
        public DirectoryInfo PythonVEnv
        {
            get
            {
                if (_pythonVirtualEnv == null)
                {
                    _pythonVirtualEnv = new DirectoryInfo(Path.Combine(PythonInstallDirectory.FullName, "Projects", PythonVirtualEnvironmentName));
                }
                return _pythonVirtualEnv;
            }
        }
        private DirectoryInfo _pythonVirtualEnv = null;

        /// <summary>
        /// Path to virtual environment's Scripts folder
        /// </summary>
        public DirectoryInfo PythonVEnvScripts
        {
            get
            {
                if (_pythonVEnvScripts == null)
                {
                    _pythonVEnvScripts = new DirectoryInfo(Path.Combine(PythonVEnv.FullName, "Scripts"));
                }
                return _pythonVEnvScripts;
            }
        }
        private DirectoryInfo _pythonVEnvScripts = null;

        /// <summary>
        /// Path to virtual environment's site-packages folder
        /// </summary>
        public DirectoryInfo PythonVEnvSitePackages
        {
            get
            {
                if (_pythonSitePackages == null)
                {
                    _pythonSitePackages = new DirectoryInfo(Path.Combine(PythonVEnv.FullName, "Lib", "site-packages"));
                }
                return _pythonSitePackages;
            }
        }
        private DirectoryInfo _pythonSitePackages = null;

        /// <summary>
        /// Location of the clip_interrogator Python package.
        /// </summary>
        public DirectoryInfo PythonVEnvClipInterrogator
        {
            get
            {
                if (_pythonVEnvClipInterrogator == null)
                {
                    _pythonVEnvClipInterrogator = new DirectoryInfo(Path.Combine(PythonVEnvSitePackages.FullName, "clip_interrogator"));
                }
                return _pythonVEnvClipInterrogator;
            }
        }
        private DirectoryInfo _pythonVEnvClipInterrogator = null;

        /// <summary>
        /// Location of the Python script that will be used to scan images and generate metadata.
        /// </summary>
        public DirectoryInfo PythonVEnvDataPath
        {
            get
            {
                if (_pythonVEnvDataPath == null)
                {
                    _pythonVEnvDataPath = new DirectoryInfo(Path.Combine(PythonVEnvClipInterrogator.FullName, "data"));
                }
                return _pythonVEnvDataPath;
            }
        }
        private DirectoryInfo _pythonVEnvDataPath = null;

        /// <summary>
        /// Which CLIP model to use for image analysis. 
        /// Options include "ViT-L-14/openai", "ViT-H-14/laion2b_s32b_b79k"
        /// </summary>
        public String ClipModelName { get; set; } = "ViT-L-14/openai";

        /// <summary>
        /// Which caption model to use.
        /// Options include "blip-base", "blip-large", and "git-large-coco"
        /// </summary>
        public String CaptionModelName { get; set; } = "blip-large";

        /// <summary>
        /// If the model should use CUDA for GPU acceleration. If false, the model will run on CPU.
        /// </summary>
        public bool EnableCuda { get; set; } = true;

        /// <summary>
        /// Folders to scan.
        /// </summary>
        public List<DirectoryInfo> MemeFolders { get; set; }



        /// <summary>
        /// If the application should rename the meme image files after image classification step.
        /// </summary>
        public bool RenameFiles { get; set; }

        /// <summary>
        ///  If the application should set the meme image files' metadata after image classification step.
        /// </summary>
        public bool SetFileMetadata { get; set; }

        /// <summary>
        /// If the application should install the special-purpose meme folder search application that uses 
        /// a database of the meme images, their location, and their classifications to allow the memes to be searched.
        /// </summary>
        public bool InstallSpecialPurposeSearchApplication { get; set; }

        /// <summary>
        /// If the application should install a folder monitoring service to monitor the meme folder 
        /// for new image files, and automatically classify and rename/catalog/set metadata on the image
        /// </summary>
        public bool InstallFolderMonitorService { get; set; }

        /// <summary>
        /// Does the user's machine support CUDA and does the user wish to enable it.
        /// Enabling this installs the CUDA version of torch and torchvision.
        /// </summary>
        public bool IsCudaEnabled { get; set; } = false;

        /// <summary>
        /// Reduces the amount of VRAM needed (at the cost of some speed and quality).
        /// The default settings use about 6.3GB of VRAM.
        /// Setting this to true will use about 2.7GB of VRAM.
        /// Config.apply_low_vram_defaults()
        /// </summary>
        public bool UseLessVRAM { get; set; } = false;

        /// <summary>
        /// Set to the highest version that is less than or equal to the version of CUDA the user has installed.
        /// This controls what version of pytorch gets installed, if IsCudaEnabled is set to true.
        /// </summary>
        public CudaVersion CudaVersion { get; set; } = CudaVersion.None;

        internal string TorchPackageVersion
        {
            get
            {
                return string.Format("torch==2.1.2{0}", CudaVersionStringMapping[CudaVersion]);
            }
        }

        internal string TorchvisionPackageVersion
        {
            get
            {
                return string.Format("torchvision==0.16.2{0}", CudaVersionStringMapping[CudaVersion]);
            }
        }

        /// <summary>
        /// Maps each CudaVersion enum value to a string that will be concatenated to pytorch package string sent to pip to install .
        /// </summary>
        private static Dictionary<CudaVersion, string> CudaVersionStringMapping = new Dictionary<CudaVersion, string>()
        {
            { CudaVersion.None, "" },
            { CudaVersion.v11_8,"+cu118" },
            { CudaVersion.v12_1,"+cu121" }
        };
    }
}
