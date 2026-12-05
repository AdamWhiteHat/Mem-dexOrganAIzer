using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using MemédexOrganAIzer._2_ScanFiles;
using Microsoft.VisualBasic.ApplicationServices;
using Microsoft.WindowsAPICodePack.Shell;
using Microsoft.WindowsAPICodePack.Shell.PropertySystem;

namespace MemédexOrganAIzer._4_EnrichFiles
{
    public class FileMetadata
    {
        public static void PopulateMetadata(MemeInformation memeInfo)
        {
            try
            {
                if (!ShellFile.IsPlatformSupported)
                {
                    return;
                }

                using (ShellFile shell = ShellFile.FromFilePath(memeInfo.ImageFile.FullName))
                {
                    using (ShellProperties fileProperties = shell.Properties)
                    {
                        ShellProperties.PropertySystem sysProps = fileProperties.System;

                        //sysProps.FileDescription.Value
                        //sysProps.Category.Value
                        //sysProps.DRM.Description.Value
                        //sysProps.FindData.Value
                        //sysProps.FullText.Value
                        //sysProps.Keywords.Value
                        //sysProps.Note.ColorText.Value
                        //sysProps.Title.Value
                          

                        /*
                        Project = sysProps.Project.Value ?? "";
                        ProviderItemID = sysProps.ProviderItemID.Value ?? "";
                        OriginalFileName = sysProps.OriginalFileName.Value ?? "";
                        FileOwner = sysProps.FileOwner.Value ?? "";
                        FileVersion = sysProps.FileVersion.Value ?? "";
                        FileDescription = sysProps.FileDescription.Value ?? "";
                        Trademarks = sysProps.Trademarks.Value ?? "";
                        Link = sysProps.Link.TargetUrl.Value ?? "";
                        Copyright = sysProps.Copyright.Value ?? "";
                        Company = sysProps.Company.Value ?? "";
                        ApplicationName = sysProps.ApplicationName.Value ?? "";
                        Comment = sysProps.Comment.Value ?? "";
                        Title = sysProps.Title.Value ?? "";
                        CancellationHelper.ThrowIfCancelled();
                        MimeType = sysProps.ContentType.Value ?? "";
                        InternalName = sysProps.InternalName.Value ?? "";
                        ProductName = sysProps.Software.ProductName.Value ?? "";
                        Language = sysProps.Language.Value ?? "";
                        ComputerName = sysProps.ComputerName.Value ?? "";
                        */
                    }
                }

            }
            catch
            { }
        }

    }
}
