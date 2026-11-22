using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using System.Windows.Forms;
using MemédexOrganAIzer._0_GatherInfo.Controls;

namespace MemédexOrganAIzer._0_GatherInfo.Views
{
    public partial class WelcomeForm : WizardDialog
    {
        public WelcomeForm()
        {
            InitializeComponent();
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Back;
            this.Close();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Next;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Cancel;
            this.Close();
        }
    }
}
