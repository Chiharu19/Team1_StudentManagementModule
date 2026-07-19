using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Team1_Final_Project
{
    public partial class DeleteStudentRecord : Form
    {
        private Dashboard _dashboard;
        private Student _student;

        public DeleteStudentRecord(Dashboard dashboard, Student student)
        {
            InitializeComponent();
            _dashboard = dashboard;
            _student = student;
        }

        private void cancelBtn_Click(object sender, EventArgs e)
        {
            _dashboard.Show();
            this.Close();
        }

        private void DeleteStudentRecord_FormClosing(object sender, FormClosingEventArgs e)
        {
            _dashboard.Show();
        }

        private void DeleteStudentRecord_Load(object sender, EventArgs e)
        {
            richTextBox1.ReadOnly = true;
            richTextBox1.BorderStyle = BorderStyle.None;
            richTextBox1.ScrollBars = RichTextBoxScrollBars.None;
            richTextBox1.TabStop = false;
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
            richTextBox1.Clear();

            string studentId = _student.StudentId;
            string studentName = $"{_student.FirstName} {_student.MiddleName} {_student.LastName}";


            richTextBox1.SelectionFont = new Font("Segoe UI", 9);
            richTextBox1.AppendText("You are about to delete ");

            richTextBox1.SelectionFont = new Font("Segoe UI", 9, FontStyle.Bold);
            richTextBox1.AppendText($"{studentName} ({studentId}). ");

            richTextBox1.SelectionFont = new Font("Segoe UI", 9);
            richTextBox1.AppendText("This action cannot be undone and will remove the record from the database.");
        }

        private async void deleteBtn_Click(object sender, EventArgs e)
        {
            deleteBtn.Enabled = false;
            cancelBtn.Enabled = false;

            bool success = await Database.DeleteStudent(_student.StudentId);

            if (!success)
            {
                MessageBox.Show(
                    "Failed to delete the student record.",
                    "Delete Failed",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                deleteBtn.Enabled = true;
                cancelBtn.Enabled = true;
                return;
            }

            MessageBox.Show(
                "Student record deleted successfully.",
                "Deleted",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            _dashboard.Show();
            Close();
        }
    }
}