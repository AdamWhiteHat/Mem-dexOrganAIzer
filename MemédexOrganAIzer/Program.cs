using MemédexOrganAIzer._0_GatherInfo.Models;
using MemédexOrganAIzer._0_GatherInfo.Views;
using MemédexOrganAIzer._1_Provision.Scripts;

namespace MemédexOrganAIzer
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            WelcomeForm welcomeForm = new WelcomeForm();
            welcomeForm.FormClosed += WelcomeForm_FormClosed;
            welcomeForm.Show();

            Application.Run();
        }

        private static void WelcomeForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            WelcomeForm welcomeForm = (WelcomeForm)sender;
            if (welcomeForm.DialogResult == DialogResult.Continue)
            {
                ConfigurationForm configurationForm = new ConfigurationForm();
                configurationForm.FormClosed += ConfigurationForm_FormClosed;
                configurationForm.Show();
            }
            else if (welcomeForm.DialogResult == DialogResult.Cancel)
            {
                Application.Exit();
            }
        }

        private static void ConfigurationForm_FormClosed(object? sender, FormClosedEventArgs e)
        {
            ConfigurationForm configurationForm = (ConfigurationForm)sender;
            if (configurationForm.DialogResult == DialogResult.Continue)
            {
                // Serialize the gathered configurations
                Application.Exit();
            }
            else if (configurationForm.DialogResult == DialogResult.Cancel)
            {
                Application.Exit();
            }
        }
    }
}