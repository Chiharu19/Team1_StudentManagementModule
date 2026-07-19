using System.Globalization;

namespace Team1_Final_Project
{
    public partial class UpdateStudent : Form
    {
        private readonly Dashboard _dashboard;
        private Student _student;

        // Cache all programs
        private List<CollegeProgram> _programs = new();

        private bool _loading = false;
        public UpdateStudent(Dashboard dashboardForm, Student student)
        {
            InitializeComponent();
            _dashboard = dashboardForm;
            _student = student;
        }

        private async void UpdateStudent_Load(object sender, EventArgs e)
        {
            _loading = true;

            // Student ID & Email (read-only)
            textBoxStudentId.Text = _student.StudentId;
            textBoxUniEmail.Text = _student.Email;

            // Populate Sex
            comboBoxSex.Items.Clear();
            comboBoxSex.Items.AddRange(new[] { "Male", "Female" });

            // Populate Months
            comboBoxBirthMonth.Items.Clear();
            comboBoxBirthMonth.Items.AddRange(
                DateTimeFormatInfo.CurrentInfo.MonthNames
                    .Where(m => !string.IsNullOrEmpty(m))
                    .ToArray());

            // Populate Years
            comboBoxBirthYear.Items.Clear();
            for (int year = DateTime.Now.Year; year >= 1900; year--)
            {
                comboBoxBirthYear.Items.Add(year);
            }

            // Load Colleges
            List<College> colleges = await Database.getColleges();

            comboBoxColleges.DataSource = colleges;
            comboBoxColleges.DisplayMember = "CollegeName";
            comboBoxColleges.ValueMember = "CollegeId";

            // Cache all Programs
            _programs = await Database.getCollegePrograms();

            PopulateFields();

            _loading = false;
        }

        private void PopulateFields()
        {
            textBoxFirstName.Text = _student.FirstName;
            textBoxMiddleName.Text = _student.MiddleName;
            textBoxLastName.Text = _student.LastName;

            comboBoxSex.SelectedItem = _student.Sex;

            comboBoxBirthMonth.SelectedIndex = _student.BirthDate.Month - 1;
            comboBoxBirthYear.SelectedItem = _student.BirthDate.Year;

            UpdateDays();

            comboBoxBirthDay.SelectedItem = _student.BirthDate.Day;

            textBoxContactNumber.Text = _student.ContactNumber;

            textBoxAddressLine.Text = _student.Address.AddressLine;
            textBoxBarangay.Text = _student.Address.Barangay;
            textBoxCity.Text = _student.Address.City;
            textBoxProvince.Text = _student.Address.Province;
            textBoxPostalCode.Text = _student.Address.PostalCode;

            comboBoxColleges.SelectedValue = _student.CollegeId;

            // Populate Program ComboBox manually
            var filteredPrograms = _programs
                .Where(p => p.CollegeId == _student.CollegeId)
                .ToList();

            comboBoxProgram.DataSource = filteredPrograms;
            comboBoxProgram.DisplayMember = "ProgramName";
            comboBoxProgram.ValueMember = "ProgramId";

            comboBoxProgram.SelectedValue = _student.ProgramId;

            comboBoxYearLevel.SelectedItem = _student.YearLevel.ToString();
            comboBoxStatus.SelectedItem = _student.Status;
        }

        private void comboBoxColleges_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_loading)
                return;

            if (comboBoxColleges.SelectedItem is not College selectedCollege)
                return;

            var filteredPrograms = _programs
                .Where(p => p.CollegeId == selectedCollege.CollegeId)
                .ToList();

            comboBoxProgram.DataSource = filteredPrograms;
            comboBoxProgram.DisplayMember = "ProgramName";
            comboBoxProgram.ValueMember = "ProgramId";

            comboBoxProgram.SelectedIndex = -1;
        }

        private void comboBoxBirthMonth_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDays();
        }

        private void comboBoxBirthYear_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDays();
        }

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

        private async void saveStudentBtn_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            List<string> changes = GetChangedFields();

            if (changes.Count == 0)
            {
                MessageBox.Show(
                    "No changes were made to the student record.",
                    "Nothing to Update",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            string message =
                "The following fields have been modified:\n\n" +
                string.Join("\n", changes.Select(c => $"• {c}")) +
                "\n\nDo you want to save these changes?";

            DialogResult result = MessageBox.Show(
                message,
                "Confirm Update",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            // Update the existing Student object
            _student.FirstName = textBoxFirstName.Text.Trim();
            _student.MiddleName = textBoxMiddleName.Text.Trim();
            _student.LastName = textBoxLastName.Text.Trim();

            _student.Sex = comboBoxSex.Text;

            _student.BirthDate = new DateOnly(
                (int)comboBoxBirthYear.SelectedItem,
                comboBoxBirthMonth.SelectedIndex + 1,
                (int)comboBoxBirthDay.SelectedItem);

            _student.ContactNumber = textBoxContactNumber.Text.Trim();

            _student.Address.AddressLine = textBoxAddressLine.Text.Trim();
            _student.Address.Barangay = textBoxBarangay.Text.Trim();
            _student.Address.City = textBoxCity.Text.Trim();
            _student.Address.Province = textBoxProvince.Text.Trim();
            _student.Address.PostalCode = textBoxPostalCode.Text.Trim();

            _student.CollegeId = comboBoxColleges.SelectedValue.ToString();
            _student.ProgramId = comboBoxProgram.SelectedValue.ToString();

            _student.YearLevel = int.Parse(comboBoxYearLevel.Text);
            _student.Status = comboBoxStatus.Text;

            bool success = await Database.UpdateStudent(_student);

            if (!success)
            {
                MessageBox.Show(
                    "Failed to update the student record.",
                    "Update Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return;
            }

            MessageBox.Show(
                "Student updated successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _dashboard.Show();
            Close();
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


        private List<string> GetChangedFields()
        {
            List<string> changes = new();

            if (_student.FirstName != textBoxFirstName.Text.Trim())
                changes.Add("First Name");

            if (_student.MiddleName != textBoxMiddleName.Text.Trim())
                changes.Add("Middle Name");

            if (_student.LastName != textBoxLastName.Text.Trim())
                changes.Add("Last Name");

            if (_student.Sex != comboBoxSex.Text)
                changes.Add("Sex");

            DateOnly newBirthDate = new DateOnly(
                (int)comboBoxBirthYear.SelectedItem,
                comboBoxBirthMonth.SelectedIndex + 1,
                (int)comboBoxBirthDay.SelectedItem);

            if (_student.BirthDate != newBirthDate)
                changes.Add("Birth Date");

            if (_student.ContactNumber != textBoxContactNumber.Text.Trim())
                changes.Add("Contact Number");

            if (_student.Address.AddressLine != textBoxAddressLine.Text.Trim())
                changes.Add("Address Line");

            if (_student.Address.Barangay != textBoxBarangay.Text.Trim())
                changes.Add("Barangay");

            if (_student.Address.City != textBoxCity.Text.Trim())
                changes.Add("City");

            if (_student.Address.Province != textBoxProvince.Text.Trim())
                changes.Add("Province");

            if (_student.Address.PostalCode != textBoxPostalCode.Text.Trim())
                changes.Add("Postal Code");

            if (_student.CollegeId != comboBoxColleges.SelectedValue.ToString())
                changes.Add("College");

            if (_student.ProgramId != comboBoxProgram.SelectedValue.ToString())
                changes.Add("Program");

            if (_student.YearLevel != int.Parse(comboBoxYearLevel.Text))
                changes.Add("Year Level");

            if (_student.Status != comboBoxStatus.Text)
                changes.Add("Status");

            return changes;
        }

        private void UpdateStudent_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dashboard.Show();
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            _dashboard.Show();
            this.Close();
        }

    }
}