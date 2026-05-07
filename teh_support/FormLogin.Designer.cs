using System.Drawing.Printing;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace teh_support
{
    partial class FormLogin
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormLogin));
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            btGoast = new Button();
            btLogin = new Button();
            tbPassvord = new TextBox();
            tbLogin = new TextBox();
            lbLogin = new Label();
            lbPassvord = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.BackgroundImage = (System.Drawing.Image)resources.GetObject("pictureBox1.BackgroundImage");
            pictureBox1.Location = new Point(156, 15);
            pictureBox1.Margin = new Padding(5);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(110, 118);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btGoast);
            panel1.Controls.Add(btLogin);
            panel1.Controls.Add(tbPassvord);
            panel1.Controls.Add(tbLogin);
            panel1.Controls.Add(lbLogin);
            panel1.Controls.Add(lbPassvord);
            panel1.Location = new Point(46, 143);
            panel1.Margin = new Padding(5);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 302);
            panel1.TabIndex = 1;
            // 
            // btGoast
            // 
            btGoast.BackColor = Color.White;
            btGoast.FlatStyle = FlatStyle.Flat;
            btGoast.Location = new Point(82, 260);
            btGoast.Margin = new Padding(6, 7, 6, 7);
            btGoast.Name = "btGoast";
            btGoast.Size = new Size(165, 35);
            btGoast.TabIndex = 5;
            btGoast.Text = "Войти как гость";
            btGoast.UseVisualStyleBackColor = false;
            btGoast.Click += BtGoast_Click;
            // 
            // btLogin
            // 
            btLogin.BackColor = Color.White;
            btLogin.FlatStyle = FlatStyle.Flat;
            btLogin.Location = new Point(82, 213);
            btLogin.Margin = new Padding(6, 7, 6, 7);
            btLogin.Name = "btLogin";
            btLogin.Size = new Size(165, 35);
            btLogin.TabIndex = 4;
            btLogin.Text = "Вход";
            btLogin.UseVisualStyleBackColor = false;
            btLogin.Click += BtLogin_Click;
            // 
            // tbPassvord
            // 
            tbPassvord.BackColor = Color.White;
            tbPassvord.BorderStyle = BorderStyle.FixedSingle;
            tbPassvord.Font = new System.Drawing.Font("Swis721 Blk BT", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            tbPassvord.Location = new Point(28, 160);
            tbPassvord.Margin = new Padding(11, 12, 11, 12);
            tbPassvord.Name = "tbPassvord";
            tbPassvord.Size = new Size(274, 30);
            tbPassvord.TabIndex = 3;
            tbPassvord.UseSystemPasswordChar = true;
            // 
            // tbLogin
            // 
            tbLogin.BackColor = Color.White;
            tbLogin.BorderStyle = BorderStyle.FixedSingle;
            tbLogin.Location = new Point(28, 60);
            tbLogin.Margin = new Padding(11, 12, 11, 12);
            tbLogin.Name = "tbLogin";
            tbLogin.Size = new Size(274, 33);
            tbLogin.TabIndex = 2;
            // 
            // lbLogin
            // 
            lbLogin.AutoSize = true;
            lbLogin.Location = new Point(127, 12);
            lbLogin.Margin = new Padding(11, 12, 11, 12);
            lbLogin.Name = "lbLogin";
            lbLogin.Size = new Size(65, 25);
            lbLogin.TabIndex = 1;
            lbLogin.Text = "Логин";
            // 
            // lbPassvord
            // 
            lbPassvord.AutoSize = true;
            lbPassvord.Location = new Point(127, 118);
            lbPassvord.Margin = new Padding(11, 12, 11, 12);
            lbPassvord.Name = "lbPassvord";
            lbPassvord.Size = new Size(78, 25);
            lbPassvord.TabIndex = 0;
            lbPassvord.Text = "Пароль";
            // 
            // FormLogin
            // 
            AutoScaleDimensions = new SizeF(11F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(192, 255, 192);
            ClientSize = new Size(423, 490);
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Font = new System.Drawing.Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(5);
            Name = "FormLogin";
            Text = "Авторизация";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Panel panel1;
        private TextBox tbLogin;
        private TextBox tbPassvord;
        private Label lbLogin;
        private Label lbPassvord;
        private Button btGoast;
        private Button btLogin;
    }
}
