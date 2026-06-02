namespace Form_filler
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            cmbPeople = new ComboBox();
            lblSelectPerson = new Label();
            cmbTemplates = new ComboBox();
            lblSelectTemplate = new Label();
            btnGenerate = new Button();
            dgvHistory = new DataGridView();
            statusStripMain = new StatusStrip();
            lblStatus = new ToolStripStatusLabel();
            panel1 = new Panel();
            btnExit = new Button();
            btnOpenFolder = new Button();
            panel3 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            statusStripMain.SuspendLayout();
            panel1.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // cmbPeople
            // 
            cmbPeople.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbPeople.FormattingEnabled = true;
            cmbPeople.Location = new Point(162, 47);
            cmbPeople.Margin = new Padding(4);
            cmbPeople.Name = "cmbPeople";
            cmbPeople.Size = new Size(439, 29);
            cmbPeople.TabIndex = 0;
            // 
            // lblSelectPerson
            // 
            lblSelectPerson.AutoSize = true;
            lblSelectPerson.ForeColor = Color.Black;
            lblSelectPerson.Location = new Point(7, 55);
            lblSelectPerson.Margin = new Padding(4, 0, 4, 0);
            lblSelectPerson.Name = "lblSelectPerson";
            lblSelectPerson.Size = new Size(130, 21);
            lblSelectPerson.TabIndex = 1;
            lblSelectPerson.Text = "Оберіть особу:";
            // 
            // cmbTemplates
            // 
            cmbTemplates.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTemplates.FormattingEnabled = true;
            cmbTemplates.Location = new Point(162, 91);
            cmbTemplates.Margin = new Padding(4);
            cmbTemplates.Name = "cmbTemplates";
            cmbTemplates.Size = new Size(439, 29);
            cmbTemplates.TabIndex = 2;
            // 
            // lblSelectTemplate
            // 
            lblSelectTemplate.AutoSize = true;
            lblSelectTemplate.ForeColor = Color.Black;
            lblSelectTemplate.Location = new Point(7, 91);
            lblSelectTemplate.Margin = new Padding(4, 0, 4, 0);
            lblSelectTemplate.Name = "lblSelectTemplate";
            lblSelectTemplate.Size = new Size(147, 21);
            lblSelectTemplate.TabIndex = 3;
            lblSelectTemplate.Text = "Оберіть шаблон:";
            // 
            // btnGenerate
            // 
            btnGenerate.BackColor = Color.FromArgb(219, 211, 252);
            btnGenerate.FlatAppearance.BorderSize = 0;
            btnGenerate.FlatStyle = FlatStyle.Flat;
            btnGenerate.ForeColor = Color.Black;
            btnGenerate.Image = (Image)resources.GetObject("btnGenerate.Image");
            btnGenerate.ImageAlign = ContentAlignment.TopCenter;
            btnGenerate.Location = new Point(0, 260);
            btnGenerate.Margin = new Padding(4);
            btnGenerate.Name = "btnGenerate";
            btnGenerate.Size = new Size(166, 77);
            btnGenerate.TabIndex = 4;
            btnGenerate.Text = "Згенерувати документ";
            btnGenerate.TextAlign = ContentAlignment.BottomCenter;
            btnGenerate.UseVisualStyleBackColor = false;
            // 
            // dgvHistory
            // 
            dgvHistory.AllowUserToAddRows = false;
            dgvHistory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvHistory.BackgroundColor = Color.White;
            dgvHistory.BorderStyle = BorderStyle.None;
            dgvHistory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Window;
            dataGridViewCellStyle1.Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(254, 252, 255);
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.False;
            dgvHistory.DefaultCellStyle = dataGridViewCellStyle1;
            dgvHistory.GridColor = Color.Black;
            dgvHistory.Location = new Point(166, 260);
            dgvHistory.Margin = new Padding(4);
            dgvHistory.Name = "dgvHistory";
            dgvHistory.ReadOnly = true;
            dgvHistory.RowTemplate.DefaultCellStyle.ForeColor = Color.Black;
            dgvHistory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvHistory.Size = new Size(647, 304);
            dgvHistory.TabIndex = 7;
            // 
            // statusStripMain
            // 
            statusStripMain.BackColor = Color.FromArgb(136, 4, 2);
            statusStripMain.Items.AddRange(new ToolStripItem[] { lblStatus });
            statusStripMain.Location = new Point(166, 656);
            statusStripMain.Name = "statusStripMain";
            statusStripMain.Padding = new Padding(1, 0, 20, 0);
            statusStripMain.Size = new Size(647, 27);
            statusStripMain.TabIndex = 8;
            statusStripMain.Text = "statusStrip1";
            // 
            // lblStatus
            // 
            lblStatus.Font = new Font("Monotype Corsiva", 14.25F, FontStyle.Italic, GraphicsUnit.Point, 204);
            lblStatus.Margin = new Padding(5, 3, 0, 2);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(144, 22);
            lblStatus.Text = "Готово до роботи.";
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(219, 211, 252);
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnOpenFolder);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(btnGenerate);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(166, 683);
            panel1.TabIndex = 9;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.FromArgb(219, 211, 252);
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.ForeColor = Color.Black;
            btnExit.Image = (Image)resources.GetObject("btnExit.Image");
            btnExit.Location = new Point(0, 487);
            btnExit.Margin = new Padding(4);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(166, 77);
            btnExit.TabIndex = 8;
            btnExit.Text = "Вихід";
            btnExit.TextAlign = ContentAlignment.BottomCenter;
            btnExit.UseVisualStyleBackColor = false;
            // 
            // btnOpenFolder
            // 
            btnOpenFolder.BackColor = Color.FromArgb(219, 211, 252);
            btnOpenFolder.FlatAppearance.BorderSize = 0;
            btnOpenFolder.FlatStyle = FlatStyle.Flat;
            btnOpenFolder.ForeColor = Color.Black;
            btnOpenFolder.Image = (Image)resources.GetObject("btnOpenFolder.Image");
            btnOpenFolder.Location = new Point(0, 365);
            btnOpenFolder.Margin = new Padding(4);
            btnOpenFolder.Name = "btnOpenFolder";
            btnOpenFolder.Size = new Size(166, 77);
            btnOpenFolder.TabIndex = 7;
            btnOpenFolder.Text = "Відкрити папку";
            btnOpenFolder.TextAlign = ContentAlignment.BottomCenter;
            btnOpenFolder.UseVisualStyleBackColor = false;
            // 
            // panel3
            // 
            panel3.BackColor = Color.FromArgb(136, 4, 2);
            panel3.Controls.Add(label1);
            panel3.Dock = DockStyle.Top;
            panel3.Location = new Point(0, 0);
            panel3.Name = "panel3";
            panel3.Size = new Size(166, 163);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Monotype Corsiva", 36F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 204);
            label1.Location = new Point(30, 55);
            label1.Name = "label1";
            label1.Size = new Size(115, 57);
            label1.TabIndex = 0;
            label1.Text = "Doki";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(219, 211, 252);
            panel2.Controls.Add(cmbPeople);
            panel2.Controls.Add(cmbTemplates);
            panel2.Controls.Add(lblSelectPerson);
            panel2.Controls.Add(lblSelectTemplate);
            panel2.Dock = DockStyle.Top;
            panel2.Location = new Point(166, 0);
            panel2.Name = "panel2";
            panel2.Padding = new Padding(3);
            panel2.Size = new Size(647, 163);
            panel2.TabIndex = 10;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(10F, 21F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(132, 105, 222);
            ClientSize = new Size(813, 683);
            Controls.Add(panel2);
            Controls.Add(statusStripMain);
            Controls.Add(dgvHistory);
            Controls.Add(panel1);
            Font = new Font("Century Gothic", 12F, FontStyle.Regular, GraphicsUnit.Point, 204);
            ForeColor = Color.FromArgb(254, 252, 255);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form filler";
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            statusStripMain.ResumeLayout(false);
            statusStripMain.PerformLayout();
            panel1.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox cmbPeople;
        private Label lblSelectPerson;
        private ComboBox cmbTemplates;
        private Label lblSelectTemplate;
        private Button btnGenerate;
        private Button btnOpenFolder3;
        private DataGridView dgvHistory;
        private StatusStrip statusStripMain;
        private ToolStripStatusLabel lblStatus;
        private Panel panel1;
        private Panel panel3;
        private Panel panel2;
        private Label label1;
        private Button btnOpenFolder;
        private Button btnExit;
    }
}
