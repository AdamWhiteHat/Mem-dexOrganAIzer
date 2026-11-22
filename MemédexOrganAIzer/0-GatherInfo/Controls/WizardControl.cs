using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MemédexOrganAIzer._0_GatherInfo.Controls
{
    public partial class WizardControl : UserControl
    {
        public int TabCount
        {
            get { return wizardPages.TabCount; }
        }

        public int TabIndex
        {
            get
            {
                return wizardPages.TabIndex;
            }
            set
            {
                wizardPages.TabIndex = value;
            }
        }

        public WizardControl()
        {
            InitializeComponent();

            wizardPages.TabIndexChanged += WizardPages_TabIndexChanged;
        }

        private void WizardPages_TabIndexChanged(object? sender, EventArgs e)
        {
            if (TabIndex == 0)
            {
                btnBack.Enabled = false;
            }
            else
            {
                btnBack.Enabled = true;
            }

            if (TabIndex == TabCount - 1)
            {
                btnNext.Enabled = false;
            }
            else
            {
                btnNext.Enabled = true;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            int previousIndex = TabIndex - 1;
            if (previousIndex >= 0)
            {
                TabIndex = previousIndex;
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            int nextIndex = TabIndex + 1;
            if (nextIndex < TabCount)
            {
                TabIndex = nextIndex;
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you wish to cancel?", "Cancel", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (this.ParentForm != null)
                {
                    this.ParentForm.Close();
                }
            }
        }
    }
}
