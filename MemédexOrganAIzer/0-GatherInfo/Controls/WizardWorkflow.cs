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
        private int _currentIndex;
        private List<WizardDialog> _dialogs;

        public WizardWorkflow()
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

        public void Begin()
        {
            if (_currentIndex != -1)
            {
                throw new Exception("Workflow is already running!");
            }
            _currentIndex = 0;

            WizardDialog currentDialog;
            WizardDialog nextDialog = _dialogs[_currentIndex];

            while (true)
            {
                currentDialog = nextDialog;

                WizardDialogResult result = currentDialog.ShowWizard();
                switch (result)
                {
                    case WizardDialogResult.Back:
                        _currentIndex--;
                        break;

                    case WizardDialogResult.Next:
                        _currentIndex++;
                        break;

                    case WizardDialogResult.Cancel:
                        _currentIndex = -2;
                        break;
                }

                if (_currentIndex >= 0 && _currentIndex < _dialogs.Count)
                {
                    nextDialog = _dialogs[_currentIndex];
                }
                else
                {
                    _currentIndex = -1;
                    break;
                }
            }
        }
    }
}
