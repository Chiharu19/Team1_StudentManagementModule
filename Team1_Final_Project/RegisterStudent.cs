using System.Globalization;

namespace Team1_Final_Project
{
    public partial class RegisterStudent : Form
    {
        // Cache the programs for this form
        private List<CollegeProgram> _programs = new();
        private Dashboard _dashboardForm;

        public RegisterStudent(Dashboard dashboardForm)
        {
            InitializeComponent();
            _dashboardForm = dashboardForm;
        }

        private async void RegisterStudent_Load(object sender, EventArgs e)
        {
            // Generate Student ID
            List<Student> students = await Database.getAllStudents();
            string newStudentId = Database.GenerateStudentId(students);

            textBoxStudentId.Text = newStudentId;
            textBoxUniEmail.Text = $"{newStudentId}@g.batstate-u.edu.ph";

            comboBoxSex.SelectedIndex = 0;

            // Populate month ComboBox
            comboBoxBirthMonth.Items.AddRange(
                DateTimeFormatInfo.CurrentInfo.MonthNames
                    .Where(m => !string.IsNullOrEmpty(m))
                    .ToArray());

            comboBoxBirthMonth.SelectedIndex = 0;

            // Populate year ComboBox
            for (int year = DateTime.Now.Year; year >= 1900; year--)
            {
                comboBoxBirthYear.Items.Add(year);
            }

            comboBoxBirthYear.SelectedIndex = 3;

            // Populate initial days
            UpdateDays();


            // Load colleges
            List<College> colleges = await Database.getColleges();

            comboBoxColleges.DataSource = colleges;
            comboBoxColleges.DisplayMember = "CollegeName";
            comboBoxColleges.ValueMember = "CollegeId";
            comboBoxColleges.SelectedItem = null;

            // Load ALL programs ONCE
            _programs = await Database.getCollegePrograms();

            comboBoxStatus.SelectedIndex = 0;

            comboBoxYearLevel.SelectedIndex = 0;
        }

        private void comboBoxBirthMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDays();
        }

        private void comboBoxBirthYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDays();
        }

        private void comboBoxColleges_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxColleges.SelectedItem is not College selectedCollege)
                return;

            var filteredPrograms = _programs
                .Where(p => p.CollegeId == selectedCollege.CollegeId)
                .ToList();

            comboBoxProgram.DataSource = filteredPrograms;
            comboBoxProgram.DisplayMember = "ProgramName";
            comboBoxProgram.ValueMember = "ProgramId";
        }

        private async void saveStudentBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            Student student = new Student
            {
                StudentId = textBoxStudentId.Text,
                FirstName = textBoxFirstName.Text.Trim(),
                LastName = textBoxLastName.Text.Trim(),
                MiddleName = textBoxMiddleName.Text.Trim(),
                Sex = comboBoxSex.Text,

                BirthDate = new DateOnly(
                    (int)comboBoxBirthYear.SelectedItem,
                    comboBoxBirthMonth.SelectedIndex + 1,
                    (int)comboBoxBirthDay.SelectedItem),

                Email = textBoxUniEmail.Text,
                ContactNumber = textBoxContactNumber.Text,

                AddressLine = textBoxAddressLine.Text.Trim(),
                Barangay = textBoxBarangay.Text.Trim(),
                City = textBoxCity.Text.Trim(),
                Province = textBoxProvince.Text.Trim(),
                PostalCode = textBoxPostalCode.Text.Trim(),

                CollegeId = comboBoxColleges.SelectedValue.ToString(),
                ProgramId = comboBoxProgram.SelectedValue.ToString(),
                YearLevel = Convert.ToInt32(comboBoxYearLevel.Text),
                Status = comboBoxStatus.Text,

                DateRegistered = DateTime.Now
            };

            bool success = await Database.AddStudent(student);

            if (success)
            {
                MessageBox.Show("Student registered successfully.");

                _dashboardForm.Show();
                this.Close();
            }
            else
            {
                MessageBox.Show("Failed to register student.");
            }
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            _dashboardForm.Show();
            this.Close();
        }


        /*
            NON EVENT METHODS
        */

        private void UpdateDays()
        {
            if (comboBoxBirthMonth.SelectedIndex == -1 ||
                comboBoxBirthYear.SelectedItem == null)
                return;

            int month = comboBoxBirthMonth.SelectedIndex + 1;
            int year = (int)comboBoxBirthYear.SelectedItem;

            int days = DateTime.DaysInMonth(year, month);

            comboBoxBirthDay.Items.Clear();

            for (int i = 1; i <= days; i++)
            {
                comboBoxBirthDay.Items.Add(i);
            }

            comboBoxBirthDay.SelectedIndex = 0;
        }

        private void LettersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsLetter(e.KeyChar) &&
                !char.IsWhiteSpace(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void NumbersOnly_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) &&
                !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private bool ValidateInputs()
        {
            // Required text fields
            if (string.IsNullOrWhiteSpace(textBoxFirstName.Text))
            {
                MessageBox.Show("First name is required.");
                textBoxFirstName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxLastName.Text))
            {
                MessageBox.Show("Last name is required.");
                textBoxLastName.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxContactNumber.Text))
            {
                MessageBox.Show("Contact number is required.");
                textBoxContactNumber.Focus();
                return false;
            }

            if (textBoxContactNumber.Text.Length != 11)
            {
                MessageBox.Show("Contact number must be exactly 11 digits.");
                textBoxContactNumber.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxAddressLine.Text))
            {
                MessageBox.Show("Address line is required.");
                textBoxAddressLine.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxBarangay.Text))
            {
                MessageBox.Show("Barangay is required.");
                textBoxBarangay.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxCity.Text))
            {
                MessageBox.Show("City is required.");
                textBoxCity.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxProvince.Text))
            {
                MessageBox.Show("Province is required.");
                textBoxProvince.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(textBoxPostalCode.Text))
            {
                MessageBox.Show("Postal code is required.");
                textBoxPostalCode.Focus();
                return false;
            }

            if (textBoxPostalCode.Text.Length != 4)
            {
                MessageBox.Show("Postal code must be exactly 4 digits.");
                textBoxPostalCode.Focus();
                return false;
            }

            // ComboBoxes
            if (comboBoxSex.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a sex.");
                comboBoxSex.Focus();
                return false;
            }

            if (comboBoxBirthDay.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a birth day.");
                comboBoxBirthDay.Focus();
                return false;
            }

            if (comboBoxBirthMonth.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a birth month.");
                comboBoxBirthMonth.Focus();
                return false;
            }

            if (comboBoxBirthYear.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a birth year.");
                comboBoxBirthYear.Focus();
                return false;
            }

            if (comboBoxColleges.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a college.");
                comboBoxColleges.Focus();
                return false;
            }

            if (comboBoxProgram.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a program.");
                comboBoxProgram.Focus();
                return false;
            }

            return true;
        }

        private void RegisterStudent_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dashboardForm.Show();
        }
    }
}