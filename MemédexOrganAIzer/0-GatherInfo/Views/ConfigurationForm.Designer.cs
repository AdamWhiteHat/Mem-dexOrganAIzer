namespace MemédexOrganAIzer._0_GatherInfo.Views
{
    partial class ConfigurationForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnNext = new Button();
            btnBack = new Button();
            panel1 = new Panel();
            btnCancel = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnNext
            // 
            btnNext.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnNext.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnNext.Location = new Point(116, 10);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(100, 31);
            btnNext.TabIndex = 10;
            btnNext.Text = "Next >";
            btnNext.UseVisualStyleBackColor = true;
            btnNext.Click += btnNext_Click;
            // 
            // btnBack
            // 
            btnBack.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnBack.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnBack.Location = new Point(12, 10);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(100, 31);
            btnBack.TabIndex = 11;
            btnBack.Text = "< Back";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnNext);
            panel1.Controls.Add(btnBack);
            panel1.Controls.Add(btnCancel);
            panel1.Location = new Point(444, 521);
            panel1.Name = "panel1";
            panel1.Size = new Size(333, 50);
            panel1.TabIndex = 13;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Font = new Font("Microsoft Sans Serif", 9.75F);
            btnCancel.Location = new Point(226, 10);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(100, 31);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // ConfigurationForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(782, 579);
            Controls.Add(panel1);
            MinimumSize = new Size(800, 620);
            Name = "ConfigurationForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Configuration";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Button btnNext;
        private Button btnBack;
        private Panel panel1;
        private Button btnCancel;
    }
}