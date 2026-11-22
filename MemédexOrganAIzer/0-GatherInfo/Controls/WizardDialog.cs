using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemédexOrganAIzer._0_GatherInfo.Controls
{
    public abstract class WizardDialog : Form
    {
        public int WorkflowIndex { get; set; }
        public WizardWorkflow Workflow { get; set; }
        public WizardDialogResult WizardResult
        {
            get { return _wizardResult; }
            set
            {
                _wizardResult = value;
                this.DialogResult = DialogResult.OK;
            }
        }
        private WizardDialogResult _wizardResult;

        public WizardDialogResult ShowWizard()
        {
            this.ShowDialog();
            return _wizardResult;
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Back;
            this.Close();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Next;
            this.Close();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Cancel;
            this.Close();
        }
    }
}
