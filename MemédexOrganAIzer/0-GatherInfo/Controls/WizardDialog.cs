using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemédexOrganAIzer._0_GatherInfo.Controls
{
    public class WizardDialog : Form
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

        public void ShowWizard()
        {
            this.Show();
        }

        protected void btnBack_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Back;
            Workflow.PreviousWizard();
        }

        protected void btnNext_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Next;
            Workflow.NextWizard();
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            this.WizardResult = WizardDialogResult.Cancel;
            Workflow.CancelWizard();
        }
    }
}
