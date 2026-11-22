namespace MemédexOrganAIzer._0_GatherInfo.Controls
{
    partial class WizardControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            wizardPages = new WizardPages();
            tabPage1 = new TabPage();
            tabPage2 = new TabPage();
            tableLayoutPanel1 = new TableLayoutPanel();
            panelTop = new Panel();
            panelBottom = new Panel();
            flowLayoutLeft = new FlowLayoutPanel();
            btnBack = new Button();
            flowLayoutRight = new FlowLayoutPanel();
            btnCancel = new Button();
            btnNext = new Button();
            wizardPages.SuspendLayout();
            tableLayoutPanel1.SuspendLayout();
            panelTop.SuspendLayout();
            panelBottom.SuspendLayout();
            flowLayoutLeft.SuspendLayout();
            flowLayoutRight.SuspendLayout();
            SuspendLayout();
            // 
            // wizardPages
            // 
            wizardPages.Controls.Add(tabPage1);
            wizardPages.Controls.Add(tabPage2);
            wizardPages.Dock = DockStyle.Fill;
            wizardPages.Location = new Point(0, 0);
            wizardPages.Margin = new Padding(0);
            wizardPages.Name = "wizardPages";
            wizardPages.Padding = new Point(0, 0);
            wizardPages.SelectedIndex = 0;
            wizardPages.Size = new Size(741, 530);
            wizardPages.TabIndex = 0;
            wizardPages.TabStop = false;
            // 
            // tabPage1
            // 
            tabPage1.Location = new Point(4, 24);
            tabPage1.Margin = new Padding(0);
            tabPage1.Name = "tabPage1";
            tabPage1.Size = new Size(733, 502);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "tabPage1";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // tabPage2
            // 
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(733, 502);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "tabPage2";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // tableLayoutPanel1
            // 
            tableLayoutPanel1.ColumnCount = 1;
            tableLayoutPanel1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tableLayoutPanel1.Controls.Add(panelTop, 0, 0);
            tableLayoutPanel1.Controls.Add(panelBottom, 0, 1);
            tableLayoutPanel1.Dock = DockStyle.Fill;
            tableLayoutPanel1.Location = new Point(0, 0);
            tableLayoutPanel1.Margin = new Padding(0);
            tableLayoutPanel1.Name = "tableLayoutPanel1";
            tableLayoutPanel1.RowCount = 2;
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 90F));
            tableLayoutPanel1.RowStyles.Add(new RowStyle(SizeType.Percent, 10F));
            tableLayoutPanel1.Size = new Size(741, 589);
            tableLayoutPanel1.TabIndex = 1;
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(wizardPages);
            panelTop.Dock = DockStyle.Fill;
            panelTop.Location = new Point(0, 0);
            panelTop.Margin = new Padding(0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(741, 530);
            panelTop.TabIndex = 0;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(flowLayoutLeft);
            panelBottom.Controls.Add(flowLayoutRight);
            panelBottom.Dock = DockStyle.Fill;
            panelBottom.Location = new Point(0, 530);
            panelBottom.Margin = new Padding(0);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(741, 59);
            panelBottom.TabIndex = 1;
            // 
            // flowLayoutLeft
            // 
            flowLayoutLeft.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            flowLayoutLeft.Controls.Add(btnBack);
            flowLayoutLeft.Location = new Point(4, 0);
            flowLayoutLeft.Margin = new Padding(0);
            flowLayoutLeft.Name = "flowLayoutLeft";
            flowLayoutLeft.Size = new Size(200, 56);
            flowLayoutLeft.TabIndex = 3;
            // 
            // btnBack
            // 
            btnBack.Location = new Point(3, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 30);
            btnBack.TabIndex = 0;
            btnBack.Text = "Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // flowLayoutRight
            // 
            flowLayoutRight.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            flowLayoutRight.Controls.Add(btnCancel);
            flowLayoutRight.Controls.Add(btnNext);
            flowLayoutRight.FlowDirection = FlowDirection.RightToLeft;
            flowLayoutRight.Location = new Point(480, 0);
            flowLayoutRight.Margin = new Padding(0);
            flowLayoutRight.Name = "flowLayoutRight";
            flowLayoutRight.Size = new Size(257, 56);
            flowLayoutRight.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnCancel.Location = new Point(154, 3);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 30);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnNext
            // 
            btnNext.Location = new Point(48, 3);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 30);
            btnNext.TabIndex = 0;
            btnNext.Text = "Next";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // WizardControl
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(tableLayoutPanel1);
            Name = "WizardControl";
            Size = new Size(741, 589);
            wizardPages.ResumeLayout(false);
            tableLayoutPanel1.ResumeLayout(false);
            panelTop.ResumeLayout(false);
            panelBottom.ResumeLayout(false);
            flowLayoutLeft.ResumeLayout(false);
            flowLayoutRight.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private WizardPages wizardPages;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private TableLayoutPanel tableLayoutPanel1;
        private Panel panelTop;
        private Panel panelBottom;
        private Button btnCancel;
        private Button btnNext;
        private FlowLayoutPanel flowLayoutLeft;
        private FlowLayoutPanel flowLayoutRight;
        private Button btnBack;
    }
}
