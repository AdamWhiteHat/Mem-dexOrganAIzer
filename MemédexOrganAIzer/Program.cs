using MemédexOrganAIzer._0_GatherInfo.Controls;
using MemédexOrganAIzer._0_GatherInfo.Models;
using MemédexOrganAIzer._0_GatherInfo.Views;
using MemédexOrganAIzer._1_Provision.Scripts;

namespace MemédexOrganAIzer
{
    internal static class Program
    {
        internal static WizardWorkflow workflow;

        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            List<WizardDialog> dialogs = new List<WizardDialog>()
            {
                new WelcomeForm(),
                new ConfigurationForm(),
                new ProvisionForm(),
                new ScanForm(),
                new SummaryForm()
            };

            workflow = new WizardWorkflow(dialogs);
            workflow.Begin();

            Application.Run();
        }
    }
}