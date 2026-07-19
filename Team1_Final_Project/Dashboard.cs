using System.Drawing.Drawing2D;

namespace Team1_Final_Project
{
    public partial class Dashboard : Form
    {

        private List<Student> _students = new List<Student>();

        public Dashboard()
        {
            InitializeComponent();
        }

        private async void Dashboard_Activated(object sender, EventArgs e)
        {
            // UI change
            GraphicsPath path = new GraphicsPath();

            int radius = 20;

            path.AddArc(0, 0, radius, radius, 180, 90);
            path.AddArc(refreshBtn.Width - radius, 0, radius, radius, 270, 90);
            path.AddArc(refreshBtn.Width - radius, refreshBtn.Height - radius, radius, radius, 0, 90);
            path.AddArc(0, refreshBtn.Height - radius, radius, radius, 90, 90);

            path.CloseFigure();

            refreshBtn.Region = new Region(path);

            // Change color after clicking 
            refreshBtn.BackColor = Color.FromArgb(122, 58, 71); // #7A3A47
            refreshBtn.ForeColor = Color.White;


            // loading overlay
            loadingPanel.Dock = DockStyle.Fill;
            loadingPanel.BringToFront();
            loadingPanel.Visible = true;

            labelLoading.Location = new Point(
            (loadingPanel.Width - labelLoading.Width) / 2,
            (loadingPanel.Height - labelLoading.Height) / 2);

            // other setup
            regBtn.Focus();
            comboBoxStatusFilter.SelectedIndex = 0;


            // dataGridView1 setup  
            dataGridView1.AutoGenerateColumns = false;
            _students = await Database.getAllStudents();
            List<College> colleges = await Database.getColleges();
            List<CollegeProgram> programs = await Database.getCollegePrograms();

            foreach (var student in _students)
            {
                student.CollegeName = colleges
                    .FirstOrDefault(c => c.CollegeId == student.CollegeId)?
                    .CollegeName;
                student.ProgramName = programs
                    .FirstOrDefault(p => p.ProgramId == student.ProgramId)?
                    .ProgramName;
            }

            dataGridView1.Columns.Clear();

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Student ID",
                DataPropertyName = "StudentId"

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Firstname",
                DataPropertyName = "FirstName"

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Lastname",
                DataPropertyName = "LastName"

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Sex",
                DataPropertyName = "Sex"

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Birthdate",
                DataPropertyName = "Birthdate"

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "College",
                DataPropertyName = "CollegeName",
                FillWeight = 200
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Program Name",
                DataPropertyName = "ProgramName",
                FillWeight = 180
            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Year Level",
                DataPropertyName = "YearLevel",
                FillWeight = 80

            });

            dataGridView1.Columns.Add(new DataGridViewTextBoxColumn
            {
                HeaderText = "Status",
                DataPropertyName = "Status"

            });

            dataGridView1.DataSource = _students;
            loadingPanel.Visible = false;

        }

        private void button3_Click(object sender, EventArgs e) // refresh button click event
        {
            // Refresh the data
            Dashboard_Activated(sender, e);
        }

        private void regBtn_Click_1(object sender, EventArgs e) // register button click event
        {
            RegisterStudent registerForm = new RegisterStudent(this);
            this.Hide();
            registerForm.Show();
        }

        private void comboBoxStatusFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            string status = comboBoxStatusFilter.Text;

            if (status == "All")
            {
                dataGridView1.DataSource = _students;
            }
            else
            {
                dataGridView1.DataSource = _students
                    .Where(s => s.Status == status)
                    .ToList();
            }
        }

        private void ApplyFilters(object sender, EventArgs e)
        {
            /*
                Applies searching for:
                    studentId, FirstName, LastName, CollegeName, ProgramName
             */


            IEnumerable<Student> filtered = _students;

            if (comboBoxStatusFilter.Text != "All")
            {
                filtered = filtered.Where(s => s.Status == comboBoxStatusFilter.Text);
            }

            if (!string.IsNullOrWhiteSpace(textBoxSearch.Text))
            {
                string search = textBoxSearch.Text.ToLower();

                filtered = filtered.Where(s =>
                    (s.StudentId?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.FirstName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.LastName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.CollegeName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false) ||
                    (s.ProgramName?.Contains(search, StringComparison.OrdinalIgnoreCase) ?? false));
            }

            dataGridView1.DataSource = filtered.ToList();
        }

        private void ViewBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Student student = (Student)dataGridView1.SelectedRows[0].DataBoundItem;

            ViewStudent viewForm = new ViewStudent(this, student);
            viewForm.Show();
            this.Hide();
        }

        private void updateBtn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Student student = (Student)dataGridView1.SelectedRows[0].DataBoundItem;

            UpdateStudent updateForm = new UpdateStudent(this, student);
            updateForm.Show();
            this.Hide();
        }

        private void deleteBtn_Click(object sender, EventArgs e)
        {

            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student.");
                return;
            }

            Student student = (Student)dataGridView1.SelectedRows[0].DataBoundItem;

            DeleteStudentRecord deleteStudentRecordForm = new DeleteStudentRecord(this, student);
            deleteStudentRecordForm.Show();
            this.Hide();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {
        }
    }
}
