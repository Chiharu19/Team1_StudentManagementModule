using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Team1_Final_Project
{
    public partial class ViewStudent : Form
    {
        private Dashboard _dashboardForm;
        private Student _student;
        public ViewStudent(Dashboard dashboardForm, Student student)
        {
            InitializeComponent();
            _dashboardForm = dashboardForm;
            _student = student;
        }

        private void backToDashboardBtn_Click(object sender, EventArgs e)
        {
            _dashboardForm.Show();

            this.Close();
        }

        private void ViewStudent_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dashboardForm.Show();
        }

        private void ViewStudent_Load(object sender, EventArgs e)
        {
            PopulateFields();
            backToDashboardBtn.Focus();
        }

        private async void refreshBtn_Click(object sender, EventArgs e)
        {
            refreshBtn.Enabled = false;

            try
            {
                Student student = await Database.getStudent(_student.StudentId);

                if (student == null)
                {
                    MessageBox.Show("The student record no longer exists.");
                    Close();
                    return;
                }

                // Preserve the display names
                student.CollegeName = _student.CollegeName;
                student.ProgramName = _student.ProgramName;

                _student = student;

                PopulateFields();

                MessageBox.Show("Student information refreshed.");
            }
            finally
            {
                refreshBtn.Enabled = true;
            }
        }

        private void PopulateFields()
        {
            // Basic Information
            textBoxStudentId.Text = _student.StudentId;
            textBoxEmail.Text = _student.Email;
            textBoxFullName.Text = _student.FirstName + " " + _student.MiddleName + " " + _student.LastName;
            textBoxSex.Text = _student.Sex;

            // Birth Date
            textBoxBirthDate.Text = _student.BirthDate.ToString("MMMM dd, yyyy");

            // Contact Information
            textBoxContactNumber.Text = _student.ContactNumber;
            textBoxAddressLine.Text = _student.Address.AddressLine;
            textBoxBarangay.Text = _student.Address.Barangay;
            textBoxCity.Text = _student.Address.City;
            textBoxProvince.Text = _student.Address.Province;
            textBoxPostalCode.Text = _student.Address.PostalCode;

            // Academic Information
            textBoxCollege.Text = _student.CollegeName;
            textBoxProgram.Text = _student.ProgramName;
            textBoxYearLevel.Text = _student.YearLevel.ToString();
            textBoxStatus.Text = _student.Status;

            // Registration
            textBoxDateRegistered.Text =
                _student.DateRegistered.ToString("MMMM dd, yyyy hh:mm tt");
        }
    }
}

