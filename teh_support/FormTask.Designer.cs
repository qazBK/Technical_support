///////////////////////////////////////// дизайнер
namespace teh_support
{
    partial class FormTask
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            label1 = new Label();
            btExit = new Button();
            button1 = new Button();
            mainPanel = new Panel();
            lbTaskName = new Label();
            lbUser = new Label();
            linkLbUser = new LinkLabel();
            lbDescription = new Label();
            image = new PictureBox();
            flowLayoutPanelStat = new FlowLayoutPanel();
            lbStat = new Label();
            lbStatPC = new Label();
            panel3 = new Panel();
            label2 = new Label();
            richTextBox1 = new RichTextBox();
            buttonPerform = new Button();
            flowLayoutPanelComments = new FlowLayoutPanel();
            lbCommentsTitle = new Label();
            panel1.SuspendLayout();
            mainPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)image).BeginInit();
            flowLayoutPanelStat.SuspendLayout();
            panel3.SuspendLayout();
            flowLayoutPanelComments.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.YellowGreen;
            panel1.Controls.Add(label1);
            panel1.Controls.Add(btExit);
            panel1.Controls.Add(button1);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4);
            panel1.Name = "panel1";
            panel1.Size = new Size(800, 75);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(10, 9);
            label1.Name = "label1";
            label1.Size = new Size(239, 35);
            label1.TabIndex = 10;
            label1.Text = "Тех - Поддержка";
            // 
            // btExit
            // 
            btExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btExit.BackColor = Color.IndianRed;
            btExit.FlatStyle = FlatStyle.Flat;
            btExit.ForeColor = Color.White;
            btExit.Location = new Point(753, 3);
            btExit.Name = "btExit";
            btExit.Size = new Size(42, 42);
            btExit.TabIndex = 6;
            btExit.Text = "✖";
            btExit.UseVisualStyleBackColor = false;
            btExit.Click += btExit_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.Location = new Point(703, 3);
            button1.Name = "button1";
            button1.Size = new Size(42, 42);
            button1.TabIndex = 1;
            button1.Text = "👤";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // mainPanel
            // 
            mainPanel.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            mainPanel.AutoScroll = true;
            mainPanel.BackColor = Color.FromArgb(192, 255, 192);
            mainPanel.Controls.Add(lbTaskName);
            mainPanel.Controls.Add(lbUser);
            mainPanel.Controls.Add(linkLbUser);
            mainPanel.Controls.Add(lbDescription);
            mainPanel.Controls.Add(image);
            mainPanel.Controls.Add(flowLayoutPanelStat);
            mainPanel.Controls.Add(panel3);
            mainPanel.Controls.Add(flowLayoutPanelComments);
            mainPanel.Location = new Point(0, 75);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(800, 451);
            mainPanel.TabIndex = 1;
            // 
            // lbTaskName
            // 
            lbTaskName.AutoSize = true;
            lbTaskName.Font = new Font("Times New Roman", 20.25F, FontStyle.Bold);
            lbTaskName.Location = new Point(15, 15);
            lbTaskName.Name = "lbTaskName";
            lbTaskName.Size = new Size(133, 31);
            lbTaskName.TabIndex = 0;
            lbTaskName.Text = "Название";
            // 
            // lbUser
            // 
            lbUser.AutoSize = true;
            lbUser.Font = new Font("Times New Roman", 12F);
            lbUser.Location = new Point(15, 60);
            lbUser.Name = "lbUser";
            lbUser.Size = new Size(104, 19);
            lbUser.TabIndex = 1;
            lbUser.Text = "Пользователь:";
            // 
            // linkLbUser
            // 
            linkLbUser.AutoSize = true;
            linkLbUser.Font = new Font("Times New Roman", 12F);
            linkLbUser.Location = new Point(130, 60);
            linkLbUser.Name = "linkLbUser";
            linkLbUser.Size = new Size(38, 19);
            linkLbUser.TabIndex = 2;
            linkLbUser.TabStop = true;
            linkLbUser.Text = "User";
            linkLbUser.LinkClicked += linkLbUser_LinkClicked;
            // 
            // lbDescription
            // 
            lbDescription.Font = new Font("Times New Roman", 12F);
            lbDescription.Location = new Point(15, 95);
            lbDescription.Name = "lbDescription";
            lbDescription.Size = new Size(750, 60);
            lbDescription.TabIndex = 3;
            lbDescription.Text = "Описание:";
            // 
            // image
            // 
            image.BorderStyle = BorderStyle.FixedSingle;
            image.Location = new Point(15, 170);
            image.Name = "image";
            image.Size = new Size(200, 150);
            image.SizeMode = PictureBoxSizeMode.Zoom;
            image.TabIndex = 4;
            image.TabStop = false;
            image.Visible = false;
            // 
            // flowLayoutPanelStat
            // 
            flowLayoutPanelStat.AutoSize = true;
            flowLayoutPanelStat.BackColor = Color.Transparent;
            flowLayoutPanelStat.Controls.Add(lbStat);
            flowLayoutPanelStat.Controls.Add(lbStatPC);
            flowLayoutPanelStat.Location = new Point(15, 335);
            flowLayoutPanelStat.Name = "flowLayoutPanelStat";
            flowLayoutPanelStat.Size = new Size(500, 100);
            flowLayoutPanelStat.TabIndex = 5;
            // 
            // lbStat
            // 
            lbStat.BackColor = Color.PaleGreen;
            lbStat.BorderStyle = BorderStyle.FixedSingle;
            lbStat.Font = new Font("Consolas", 11F);
            lbStat.Location = new Point(3, 0);
            lbStat.Name = "lbStat";
            lbStat.Padding = new Padding(10);
            lbStat.Size = new Size(220, 40);
            lbStat.TabIndex = 4;
            lbStat.Text = "стат";
            // 
            // lbStatPC
            // 
            lbStatPC.AutoSize = true;
            lbStatPC.BackColor = Color.PaleGreen;
            lbStatPC.BorderStyle = BorderStyle.FixedSingle;
            lbStatPC.Font = new Font("Consolas", 11F);
            lbStatPC.Location = new Point(229, 0);
            lbStatPC.Name = "lbStatPC";
            lbStatPC.Padding = new Padding(10);
            lbStatPC.Size = new Size(62, 40);
            lbStatPC.TabIndex = 5;
            lbStatPC.Text = "стат";
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(220, 255, 220);
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(label2);
            panel3.Controls.Add(richTextBox1);
            panel3.Controls.Add(buttonPerform);
            panel3.Location = new Point(15, 450);
            panel3.Name = "panel3";
            panel3.Size = new Size(750, 150);
            panel3.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            label2.Location = new Point(10, 10);
            label2.Name = "label2";
            label2.Size = new Size(59, 19);
            label2.TabIndex = 0;
            label2.Text = "Отчет:";
            // 
            // richTextBox1
            // 
            richTextBox1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            richTextBox1.Location = new Point(10, 35);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(725, 70);
            richTextBox1.TabIndex = 1;
            richTextBox1.Text = "";
            // 
            // buttonPerform
            // 
            buttonPerform.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            buttonPerform.AutoSize = true;
            buttonPerform.BackColor = Color.GreenYellow;
            buttonPerform.FlatStyle = FlatStyle.Flat;
            buttonPerform.Font = new Font("Times New Roman", 12F, FontStyle.Bold);
            buttonPerform.Location = new Point(635, 109);
            buttonPerform.Name = "buttonPerform";
            buttonPerform.Size = new Size(105, 31);
            buttonPerform.TabIndex = 2;
            buttonPerform.Text = "Выполнить";
            buttonPerform.UseVisualStyleBackColor = false;
            buttonPerform.Click += buttonPerform_Click;
            // 
            // flowLayoutPanelComments
            // 
            flowLayoutPanelComments.AutoSize = true;
            flowLayoutPanelComments.BackColor = Color.FromArgb(240, 255, 240);
            flowLayoutPanelComments.BorderStyle = BorderStyle.FixedSingle;
            flowLayoutPanelComments.Controls.Add(lbCommentsTitle);
            flowLayoutPanelComments.FlowDirection = FlowDirection.TopDown;
            flowLayoutPanelComments.Location = new Point(15, 620);
            flowLayoutPanelComments.Name = "flowLayoutPanelComments";
            flowLayoutPanelComments.Padding = new Padding(10);
            flowLayoutPanelComments.Size = new Size(750, 100);
            flowLayoutPanelComments.TabIndex = 7;
            flowLayoutPanelComments.WrapContents = false;
            // 
            // lbCommentsTitle
            // 
            lbCommentsTitle.AutoSize = true;
            lbCommentsTitle.Font = new Font("Times New Roman", 14F, FontStyle.Bold);
            lbCommentsTitle.Location = new Point(13, 10);
            lbCommentsTitle.Name = "lbCommentsTitle";
            lbCommentsTitle.Size = new Size(157, 22);
            lbCommentsTitle.TabIndex = 0;
            lbCommentsTitle.Text = "💬 Комментарии";
            // 
            // FormTask
            // 
            AutoScaleDimensions = new SizeF(8F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 526);
            Controls.Add(mainPanel);
            Controls.Add(panel1);
            Font = new Font("Times New Roman", 11F);
            MinimumSize = new Size(600, 400);
            Name = "FormTask";
            Text = "Просмотр задачи";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            mainPanel.ResumeLayout(false);
            mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)image).EndInit();
            flowLayoutPanelStat.ResumeLayout(false);
            flowLayoutPanelStat.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            flowLayoutPanelComments.ResumeLayout(false);
            flowLayoutPanelComments.PerformLayout();
            ResumeLayout(false);


        }

        #region Поля
        private Panel panel1;
        private Label label1;
        private Button btExit;
        private Button button1;
        private Panel mainPanel;
        private Label lbTaskName;
        private Label lbUser;
        private LinkLabel linkLbUser;
        private Label lbDescription;
        private PictureBox image;
        private FlowLayoutPanel flowLayoutPanelStat;
        private Label lbStat;
        private Label lbStatPC;
        private Panel panel3;
        private Label label2;
        private RichTextBox richTextBox1;
        private Button buttonPerform;

        private FlowLayoutPanel flowLayoutPanelComments;
        private Label lbCommentsTitle;
        #endregion
    }
}