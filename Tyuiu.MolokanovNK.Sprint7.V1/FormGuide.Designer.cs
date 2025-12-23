namespace Tyuiu.MolokanovNK.Sprint7.V1
{
    partial class FormGuide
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormGuide));
            labelGuide = new Label();
            buttonOk_MNK = new Button();
            SuspendLayout();
            // 
            // labelGuide
            // 
            labelGuide.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            labelGuide.AutoSize = true;
            labelGuide.Location = new Point(12, 9);
            labelGuide.Name = "labelGuide";
            labelGuide.Size = new Size(382, 450);
            labelGuide.TabIndex = 0;
            labelGuide.Text = resources.GetString("labelGuide.Text");
            // 
            // buttonOk_MNK
            // 
            buttonOk_MNK.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonOk_MNK.Location = new Point(317, 451);
            buttonOk_MNK.Name = "buttonOk_MNK";
            buttonOk_MNK.Size = new Size(75, 23);
            buttonOk_MNK.TabIndex = 1;
            buttonOk_MNK.Text = "Oк";
            buttonOk_MNK.UseVisualStyleBackColor = true;
            buttonOk_MNK.Click += buttonOk_MNK_Click;
            // 
            // FormGuide
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 486);
            ControlBox = false;
            Controls.Add(buttonOk_MNK);
            Controls.Add(labelGuide);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormGuide";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "О программе";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label labelGuide;
        private Button buttonOk_MNK;
    }
}