using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MemédexOrganAIzer._0_GatherInfo.Controls
{
    public class WizardWorkflow : ICollection<WizardDialog>
    {
        public int DialogCount
        {
            get
            {
                return _dialogs.Count;
            }
        }

        private int _currentIndex;
        private WizardDialog _currentDialog;
        private List<WizardDialog> _dialogs;

        private WizardWorkflow()
        {
            _currentIndex = -1;
            _dialogs = new List<WizardDialog>();
        }

        public WizardWorkflow(IEnumerable<WizardDialog> collection)
            : this()
        {
            foreach (WizardDialog dialog in collection)
            {
                this.Add(dialog);
            }
        }

        public void Add(WizardDialog item)
        {
            int newIndex = _dialogs.Count;
            item.WorkflowIndex = newIndex;
            item.Workflow = this;
            _dialogs.Add(item);
        }

        public bool Remove(WizardDialog item)
        {
            if (!this.Contains(item))
            {
                return true;
            }

            int oldIndex = item.WorkflowIndex;

            item.WorkflowIndex = -1;
            item.Workflow = null;
            _dialogs.RemoveAt(oldIndex);

            for (int i = oldIndex; i < _dialogs.Count; i++)
            {
                WizardDialog adjust = _dialogs[i];
                adjust.WorkflowIndex = _dialogs.IndexOf(adjust);
            }

            return true;
        }

        public void Clear()
        {
            foreach (WizardDialog item in _dialogs.ToArray().Reverse())
            {
                this.Remove(item);
            }
        }

        public int Count { get { return _dialogs.Count; } }
        public bool IsReadOnly { get { return false; } }
        public bool Contains(WizardDialog item) => _dialogs.Contains(item);
        public void CopyTo(WizardDialog[] array, int arrayIndex) => _dialogs.CopyTo(array, arrayIndex);
        public IEnumerator<WizardDialog> GetEnumerator() => _dialogs.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => _dialogs.GetEnumerator();

        public bool CanShowWizard(int wizardIndex)
        {
            if (wizardIndex < 0)
            {
                return false;
            }
            return (wizardIndex < DialogCount);
        }

        public void Begin()
        {
            if (_currentIndex != -1)
            {
                throw new Exception("Workflow is already running!");
            }
            NextWizard();
        }

        public void PreviousWizard()
        {
            ShowWizard(_currentIndex - 1);
        }

        public void NextWizard()
        {
            ShowWizard(_currentIndex + 1);
        }

        public void CancelWizard()
        {
            if (_currentDialog != null)
            {
                _currentDialog.Close();
            }
            Application.Exit();
        }

        private void ShowWizard(int wizardIndex)
        {
            if (_currentDialog != null)
            {
                _currentDialog.Close();
            }

            if (CanShowWizard(wizardIndex))
            {
                _currentIndex = wizardIndex;
                _currentDialog = _dialogs[_currentIndex];
                _currentDialog.ShowWizard();
            }
            else
            {
                Application.Exit();
            }
        }
    }
}
