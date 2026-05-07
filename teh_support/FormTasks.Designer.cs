namespace teh_support
{
    partial class FormTasks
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

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            panel1 = new Panel();
            button1 = new Button();
            flowLayoutPanel1 = new FlowLayoutPanel();
            lbTayp = new Label();
            comboBoxTayp = new ComboBox();
            lbStatus = new Label();
            comboBoxStatus = new ComboBox();
            lbPrioritet = new Label();
            comboBoxPrioritet = new ComboBox();
            btExit = new Button();
            panel2 = new Panel();
            DgvListTasc = new DataGridView();
            label1 = new Label();
            panel1.SuspendLayout();
            flowLayoutPanel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)DgvListTasc).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(192, 255, 192);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(flowLayoutPanel1);
            panel1.Controls.Add(btExit);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Margin = new Padding(4, 4, 4, 1);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(0, 0, 0, 90);
            panel1.Size = new Size(784, 131);
            panel1.TabIndex = 0;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button1.BackColor = Color.YellowGreen;
            button1.Location = new Point(680, 5);
            button1.Name = "button1";
            button1.Size = new Size(42, 42);
            button1.TabIndex = 8;
            button1.Text = "G";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            flowLayoutPanel1.BackColor = Color.YellowGreen;
            flowLayoutPanel1.Controls.Add(lbTayp);
            flowLayoutPanel1.Controls.Add(comboBoxTayp);
            flowLayoutPanel1.Controls.Add(lbStatus);
            flowLayoutPanel1.Controls.Add(comboBoxStatus);
            flowLayoutPanel1.Controls.Add(lbPrioritet);
            flowLayoutPanel1.Controls.Add(comboBoxPrioritet);
            flowLayoutPanel1.Location = new Point(12, 51);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(760, 72);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // lbTayp
            // 
            lbTayp.AutoSize = true;
            lbTayp.Location = new Point(3, 0);
            lbTayp.Name = "lbTayp";
            lbTayp.Size = new Size(42, 21);
            lbTayp.TabIndex = 3;
            lbTayp.Text = "Тип";
            // 
            // comboBoxTayp
            // 
            comboBoxTayp.FormattingEnabled = true;
            comboBoxTayp.Location = new Point(51, 3);
            comboBoxTayp.Name = "comboBoxTayp";
            comboBoxTayp.Size = new Size(121, 29);
            comboBoxTayp.TabIndex = 0;
            comboBoxTayp.Text = "все";
            comboBoxTayp.SelectedIndexChanged += comboBoxTayp_SelectedIndexChanged;
            // 
            // lbStatus
            // 
            lbStatus.AutoSize = true;
            lbStatus.Location = new Point(178, 0);
            lbStatus.Name = "lbStatus";
            lbStatus.Size = new Size(65, 21);
            lbStatus.TabIndex = 4;
            lbStatus.Text = "Статус";
            // 
            // comboBoxStatus
            // 
            comboBoxStatus.FormattingEnabled = true;
            comboBoxStatus.Location = new Point(249, 3);
            comboBoxStatus.Name = "comboBoxStatus";
            comboBoxStatus.Size = new Size(121, 29);
            comboBoxStatus.TabIndex = 1;
            comboBoxStatus.Text = "все";
            comboBoxStatus.SelectedIndexChanged += comboBoxTayp_SelectedIndexChanged;
            // 
            // lbPrioritet
            // 
            lbPrioritet.AutoSize = true;
            lbPrioritet.Location = new Point(376, 0);
            lbPrioritet.Name = "lbPrioritet";
            lbPrioritet.Size = new Size(95, 21);
            lbPrioritet.TabIndex = 5;
            lbPrioritet.Text = "Приаритет";
            // 
            // comboBoxPrioritet
            // 
            comboBoxPrioritet.FormattingEnabled = true;
            comboBoxPrioritet.Location = new Point(477, 3);
            comboBoxPrioritet.Name = "comboBoxPrioritet";
            comboBoxPrioritet.Size = new Size(121, 29);
            comboBoxPrioritet.TabIndex = 2;
            comboBoxPrioritet.Text = "все";
            comboBoxPrioritet.SelectedIndexChanged += comboBoxTayp_SelectedIndexChanged;
            // 
            // btExit
            // 
            btExit.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btExit.BackColor = Color.IndianRed;
            btExit.FlatStyle = FlatStyle.Flat;
            btExit.ForeColor = Color.White;
            btExit.Location = new Point(730, 5);
            btExit.Margin = new Padding(5, 5, 5, 90);
            btExit.Name = "btExit";
            btExit.Size = new Size(42, 42);
            btExit.TabIndex = 5;
            btExit.Text = "B";
            btExit.UseVisualStyleBackColor = false;
            btExit.Click += BtExit_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(DgvListTasc);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 131);
            panel2.Margin = new Padding(4);
            panel2.Name = "panel2";
            panel2.Size = new Size(784, 330);
            panel2.TabIndex = 1;
            // 
            // DgvListTasc
            // 
            DgvListTasc.AllowUserToAddRows = false;
            DgvListTasc.AllowUserToDeleteRows = false;
            DgvListTasc.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            DgvListTasc.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            DgvListTasc.BackgroundColor = SystemColors.Window;
            DgvListTasc.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            DgvListTasc.Dock = DockStyle.Fill;
            DgvListTasc.GridColor = Color.White;
            DgvListTasc.Location = new Point(0, 0);
            DgvListTasc.MultiSelect = false;
            DgvListTasc.Name = "DgvListTasc";
            DgvListTasc.RowHeadersVisible = false;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.True;
            DgvListTasc.RowsDefaultCellStyle = dataGridViewCellStyle2;
            DgvListTasc.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            DgvListTasc.Size = new Size(784, 330);
            DgvListTasc.TabIndex = 2;
            DgvListTasc.CellDoubleClick += DgvListTasc_CellDoubleClick;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Trebuchet MS", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 204);
            label1.ForeColor = Color.Black;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(222, 35);
            label1.TabIndex = 9;
            label1.Text = "Тех - Подержка";
            // 
            // FormTasks
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(784, 461);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Font = new Font("Times New Roman", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            Margin = new Padding(4);
            Name = "FormTasks";
            Text = "Задачи";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            flowLayoutPanel1.ResumeLayout(false);
            flowLayoutPanel1.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)DgvListTasc).EndInit();
            ResumeLayout(false);
        }



        private Panel panel1;
        private Panel panel2;
        private Button btExit;
        private DataGridView DgvListTasc;
        private FlowLayoutPanel flowLayoutPanel1;
        private ComboBox comboBoxTayp;
        private ComboBox comboBoxStatus;
        private ComboBox comboBoxPrioritet;
        private Label lbTayp;
        private Label lbStatus;
        private Label lbPrioritet;
        private Button button1;
        private Label label1;
    }

}