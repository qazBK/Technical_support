namespace teh_support
{
    partial class FormUserInfo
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
            lbIcom = new Label();
            lbUsName = new Label();
            lbInfo = new Label();
            lbPs = new Label();
            SuspendLayout();
            // 
            // lbIcom
            // 
            lbIcom.AutoSize = true;
            lbIcom.Font = new Font("Segoe UI Emoji", 48F);
            lbIcom.Location = new Point(300, 50);
            lbIcom.Name = "lbIcom";
            lbIcom.Size = new Size(125, 85);
            lbIcom.TabIndex = 2;
            lbIcom.Text = "👑";
            lbIcom.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbUsName
            // 
            lbUsName.AutoSize = true;
            lbUsName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lbUsName.Location = new Point(300, 130);
            lbUsName.Name = "lbUsName";
            lbUsName.Size = new Size(0, 30);
            lbUsName.TabIndex = 1;
            lbUsName.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lbInfo
            // 
            lbInfo.AutoSize = true;
            lbInfo.Font = new Font("Segoe UI", 12F);
            lbInfo.Location = new Point(50, 180);
            lbInfo.MaximumSize = new Size(300, 0);
            lbInfo.Name = "lbInfo";
            lbInfo.Size = new Size(0, 21);
            lbInfo.TabIndex = 0;
            lbInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // lbPs
            // 
            lbPs.AutoSize = true;
            lbPs.Font = new Font("Segoe UI Emoji", 20F);
            lbPs.Location = new Point(300, 300);
            lbPs.Name = "lbPs";
            lbPs.Size = new Size(52, 36);
            lbPs.TabIndex = 3;
            lbPs.Text = "🖥️";
            lbPs.TextAlign = ContentAlignment.MiddleCenter;
            lbPs.Click += lbPs_Click;
            // 
            // FormUserInfo
            // 
            ClientSize = new Size(300, 420);
            Controls.Add(lbInfo);
            Controls.Add(lbUsName);
            Controls.Add(lbIcom);
            Controls.Add(lbPs);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormUserInfo";
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbIcom;
        private Label lbUsName;
        private Label lbInfo;
        private Label lbPs;
    }
}