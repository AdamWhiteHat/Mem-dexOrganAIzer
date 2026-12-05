using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MemédexOrganAIzer._1_Provision.Scripts;
using MemédexOrganAIzer._0_GatherInfo.Models;
using MemédexOrganAIzer._2_ScanFiles;
using Python.Runtime;

namespace MemédexOrganAIzer._2_ScanFiles
{
    public class Scan : IDisposable
    {
        public ProductConfiguration Configuration { get; set; }

        public Scan(ProductConfiguration configuration)
        {
            Configuration = configuration;
        }

        public void Dispose()
        {
        }

        public IEnumerable<MemeInformation> CallPythonScript_AnalyzeFolder()
        {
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
    }
}
