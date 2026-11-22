using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Python.Runtime;

namespace MemédexOrganAIzer._2_ScanFiles
{
    public class MemeInformation
    {
        public MemeInformation(string fullPath)
        {
            ImageFile = new FileInfo(fullPath);
        }

        [JsonIgnore]
        public FileInfo ImageFile { get; set; }

        public Dictionary<string, Dictionary<string, float>> ImageRankings { get; set; }

        public override string ToString()
        {
            return $"File: {ImageFile.Name.ToUpper()} ({ImageFile.FullName})\n" +
                "{\n" +
                    string.Join($",{Environment.NewLine}",
                        ImageRankings.Select(
                            kvp =>
                               "\t" + $"{kvp.Key.Replace("_ranks", "")}:\t[ {string.Join(", ", kvp.Value.Select(kv => kv.Key))} ]"
                        )
                    ) +
                "\n}\n";
        }
    }
}
