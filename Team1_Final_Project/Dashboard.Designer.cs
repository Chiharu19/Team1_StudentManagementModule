

namespace Team1_Final_Project
{
    partial class Dashboard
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
            textBoxSearch = new TextBox();
            textBox5 = new TextBox();
            dataGridView1 = new DataGridView();
            updateBtn = new Button();
            ViewBtn = new Button();
            deleteBtn = new Button();
            regBtn = new Button();
            refreshBtn = new Button();
            comboBoxStatusFilter = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            loadingPanel = new Panel();
            labelLoading = new Label();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            loadingPanel.SuspendLayout();
            SuspendLayout();
            // 
            // textBoxSearch
            // 
            textBoxSearch.Location = new Point(159, 103);
            textBoxSearch.Margin = new Padding(3, 4, 3, 4);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by Student ID, First Name, Last Name, College, or Program";
            textBoxSearch.Size = new Size(615, 27);
            textBoxSearch.TabIndex = 2;
            textBoxSearch.TextChanged += ApplyFilters;
            // 
            // textBox5
            // 
            textBox5.BackColor = Color.FromArgb(93, 36, 46);
            textBox5.BorderStyle = BorderStyle.None;
            textBox5.Location = new Point(32, 152);
            textBox5.Margin = new Padding(3, 4, 3, 4);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(921, 20);
            textBox5.TabIndex = 4;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeColumns = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(32, 170);
            dataGridView1.Margin = new Padding(3, 4, 3, 4);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(921, 287);
            dataGridView1.TabIndex = 5;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            // 
            // updateBtn
            // 
            updateBtn.BackColor = Color.FromArgb(93, 36, 46);
            updateBtn.FlatStyle = FlatStyle.Flat;
            updateBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            updateBtn.ForeColor = SystemColors.Window;
            updateBtn.Location = new Point(276, 478);
            updateBtn.Margin = new Padding(3, 4, 3, 4);
            updateBtn.Name = "updateBtn";
            updateBtn.Size = new Size(120, 41);
            updateBtn.TabIndex = 6;
            updateBtn.Text = "🖊_ Update";
            updateBtn.UseVisualStyleBackColor = false;
            updateBtn.Click += updateBtn_Click;
            // 
            // ViewBtn
            // 
            ViewBtn.BackColor = Color.FromArgb(122, 58, 71);
            ViewBtn.FlatStyle = FlatStyle.Flat;
            ViewBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            ViewBtn.ForeColor = SystemColors.Window;
            ViewBtn.Location = new Point(414, 478);
            ViewBtn.Margin = new Padding(3, 4, 3, 4);
            ViewBtn.Name = "ViewBtn";
            ViewBtn.Size = new Size(120, 41);
            ViewBtn.TabIndex = 9;
            ViewBtn.Text = "👁 View";
            ViewBtn.UseVisualStyleBackColor = false;
            ViewBtn.Click += ViewBtn_Click;
            // 
            // deleteBtn
            // 
            deleteBtn.FlatStyle = FlatStyle.Flat;
            deleteBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            deleteBtn.ForeColor = Color.Red;
            deleteBtn.Location = new Point(551, 478);
            deleteBtn.Margin = new Padding(3, 4, 3, 4);
            deleteBtn.Name = "deleteBtn";
            deleteBtn.Size = new Size(120, 41);
            deleteBtn.TabIndex = 10;
            deleteBtn.Text = "🗑 Delete";
            deleteBtn.UseVisualStyleBackColor = true;
            deleteBtn.Click += deleteBtn_Click;
            // 
            // regBtn
            // 
            regBtn.BackColor = Color.FromArgb(93, 36, 46);
            regBtn.FlatStyle = FlatStyle.Flat;
            regBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            regBtn.ForeColor = SystemColors.Window;
            regBtn.Location = new Point(135, 478);
            regBtn.Margin = new Padding(3, 4, 3, 4);
            regBtn.Name = "regBtn";
            regBtn.Size = new Size(120, 41);
            regBtn.TabIndex = 11;
            regBtn.Text = "+ Register";
            regBtn.UseVisualStyleBackColor = false;
            regBtn.Click += regBtn_Click_1;
            // 
            // refreshBtn
            // 
            refreshBtn.FlatStyle = FlatStyle.Flat;
            refreshBtn.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            refreshBtn.ForeColor = Color.FromArgb(93, 36, 46);
            refreshBtn.Location = new Point(689, 478);
            refreshBtn.Margin = new Padding(3, 4, 3, 4);
            refreshBtn.Name = "refreshBtn";
            refreshBtn.Size = new Size(120, 41);
            refreshBtn.TabIndex = 12;
            refreshBtn.Text = "↻ Refresh";
            refreshBtn.UseVisualStyleBackColor = true;
            refreshBtn.Click += button3_Click;
            // 
            // comboBoxStatusFilter
            // 
            comboBoxStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxStatusFilter.FormattingEnabled = true;
            comboBoxStatusFilter.Items.AddRange(new object[] { "All", "Active", "Inactive", "Graduated", "Transferred" });
            comboBoxStatusFilter.Location = new Point(780, 100);
            comboBoxStatusFilter.Margin = new Padding(3, 4, 3, 4);
            comboBoxStatusFilter.Name = "comboBoxStatusFilter";
            comboBoxStatusFilter.Size = new Size(161, 28);
            comboBoxStatusFilter.TabIndex = 13;
            comboBoxStatusFilter.SelectedIndexChanged += comboBoxStatusFilter_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(93, 36, 46);
            label1.Location = new Point(14, 12);
            label1.Name = "label1";
            label1.Size = new Size(373, 37);
            label1.TabIndex = 14;
            label1.Text = "Student Records Dashboard";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.FromArgb(64, 64, 64);
            label2.Location = new Point(17, 55);
            label2.Name = "label2";
            label2.Size = new Size(323, 20);
            label2.TabIndex = 15;
            label2.Text = "Manage and view all registered student records";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.FromArgb(64, 64, 64);
            label3.Location = new Point(48, 105);
            label3.Name = "label3";
            label3.Size = new Size(0, 20);
            label3.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.FromArgb(93, 36, 46);
            label4.Location = new Point(35, 104);
            label4.Name = "label4";
            label4.Size = new Size(118, 20);
            label4.TabIndex = 18;
            label4.Text = "Search Student:";
            // 
            // loadingPanel
            // 
            loadingPanel.Controls.Add(labelLoading);
            loadingPanel.Location = new Point(481, 201);
            loadingPanel.Name = "loadingPanel";
            loadingPanel.Size = new Size(418, 220);
            loadingPanel.TabIndex = 19;
            // 
            // labelLoading
            // 
            labelLoading.AutoSize = true;
            labelLoading.Font = new Font("Segoe UI", 10.8F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            labelLoading.Location = new Point(157, 95);
            labelLoading.Name = "labelLoading";
            labelLoading.Size = new Size(111, 25);
            labelLoading.TabIndex = 0;
            labelLoading.Text = "Loading . . .";
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(247, 233, 235);
            ClientSize = new Size(982, 553);
            Controls.Add(loadingPanel);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(comboBoxStatusFilter);
            Controls.Add(refreshBtn);
            Controls.Add(regBtn);
            Controls.Add(deleteBtn);
            Controls.Add(ViewBtn);
            Controls.Add(updateBtn);
            Controls.Add(dataGridView1);
            Controls.Add(textBox5);
            Controls.Add(textBoxSearch);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Margin = new Padding(3, 4, 3, 4);
            MaximizeBox = false;
            Name = "Dashboard";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            Activated += Dashboard_Activated;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            loadingPanel.ResumeLayout(false);
            loadingPanel.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox textBoxSearch;
        private TextBox textBox5;
        private DataGridView dataGridView1;
        private Button updateBtn;
        private Button ViewBtn;
        private Button deleteBtn;
        private Button regBtn;
        private Button refreshBtn;
        private ComboBox comboBoxStatusFilter;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Panel loadingPanel;
        private Label labelLoading;
    }
}
