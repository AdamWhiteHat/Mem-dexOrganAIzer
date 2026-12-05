using System.Reflection;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Forms;
using MemédexOrganAIzer._0_GatherInfo.Models;
using MemédexOrganAIzer._0_GatherInfo.Views;
using MemédexOrganAIzer._1_Provision.Scripts;
using MemédexOrganAIzer._2_ScanFiles;
using Newtonsoft.Json;

namespace TestMemédexOrganAIzer
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ProductConfiguration config = new ProductConfiguration(new DirectoryInfo(@"C:\Users\CodeNinja\AppData\Roaming\Python"), "test_memedex_install001");
            config.MemeFolders = new List<DirectoryInfo>()
            {
                new DirectoryInfo(@"C:\Users\CodeNinja\Pictures\memes\test_clip_interrogator")
            };
            config.CudaVersion = CudaVersion.v12_1;
            config.IsCudaEnabled = true;

            config.MemeFolders = new List<DirectoryInfo>() { new DirectoryInfo(@"C:\Users\CodeNinja\Pictures\memes\test_clip_interrogator") };

            Console.WriteLine("Provisioning...");
            using (Provision provision = new Provision(config))
            {
                Console.WriteLine($"python -m venv \"{config.PythonVEnv.FullName}\"");
                provision.SetupVirtualEnvironment();

                Console.WriteLine("SetEnvironmentVariables:");
                provision.SetEnvironmentVariables();

                Console.WriteLine("InitializePythonRuntime:");
                provision.InitializePythonRuntime();

                Console.WriteLine($"pip install --upgrade pip");
                provision.PipUpgradePip();

                Console.WriteLine($"pip install -r requirements.txt");
                provision.PipInstallRequirementsTxt();

                Console.WriteLine($"Install: Python Scripts");
                provision.InstallPythonScripts();

                Console.WriteLine($"Install: Classification Files");
                provision.InstallClassificationFiles();

                using (Scan scanner = new Scan(config))
                {
                    StringBuilder output = new StringBuilder();
                    List<MemeInformation> results = new List<MemeInformation>();
                    foreach (MemeInformation result in scanner.CallPythonScript_AnalyzeFolder())
                    {
                        results.Add(result);

                        string serialized = result.ToString();
                        output.AppendLine(serialized);
                        //Console.WriteLine(serialized);
                    }

                    //string jsonResults = JsonConvert.SerializeObject(results, Formatting.Indented);
                    //string jsonResults = string.Join(Environment.NewLine, results.Select(mi => mi.ToString()));

                    string outputPath = Path.Combine(Path.GetDirectoryName(Assembly.GetEntryAssembly().Location), "output.txt");
                    File.WriteAllText(outputPath, output.ToString());

                }
            }
            Console.WriteLine();
            Console.WriteLine("Finished!");
            Console.WriteLine();
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            Environment.Exit(0);
            return;
        }
    }
}
