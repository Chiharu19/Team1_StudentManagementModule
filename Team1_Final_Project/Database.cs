using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Http;
using System.Text.Json;

namespace Team1_Final_Project
{
    internal class Database
    {
        private static HttpClient client = new HttpClient();

        // firebase database url and secret key
        private static string url = "https://it332-final-project-default-rtdb.asia-southeast1.firebasedatabase.app/";
        private static string secret = "h78I5J01gyPvGWahcnBsh0BqwVOCSvVZ3zn6uslG";

        public static string GenerateStudentId(List<Student> students)
        {
            string year = DateTime.Now.ToString("yy");

            if (students == null)
            {
                return $"{year}-00001";
            }
            else
            {
                int max = students
                    .Where(s => s.StudentId.StartsWith(year + "-"))
                    .Select(s => int.Parse(s.StudentId.Split('-')[1]))
                    .DefaultIfEmpty(0)
                    .Max();

                return $"{year}-{(max + 1):D5}";
            }
        }

        public async static Task<List<Student>> getAllStudents() // get list of all students
        {
            try
            {
                string url = $"{Database.url}students.json?auth={Database.secret}";
                string content = await client.GetStringAsync(url); // plain text content

                if (content == "null")
                    return null;

                Dictionary<string, Student> data = JsonSerializer.Deserialize<Dictionary<string, Student>>(content);
                /*
                    The dictionary will contain something like this:
                    {
                        "StudentId1": { "firstName": "John", "lastName": "Doe", ... },
                        "StudentId2": { "firstName": "Jane", "lastName": "Smith", ... },
                        ...
                    }
                */

                foreach (var pair in data) pair.Value.StudentId = pair.Key;
                /*
                    This takes the key (StudenID) and assigns it to the StudentId property of the Student object.
                */


                List<Student> students = data.Values.ToList();
                return students;
            }
            catch (Exception ex)
            {
                // CHANGE MESSAGE THAT ALIGNS TO USER
                MessageBox.Show($"Error retrieving students: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async static Task<Student> getStudent(string studentId) // get single student
        {
            string url = $"{Database.url}students/{studentId}.json?auth={Database.secret}";
            string content = await Database.client.GetStringAsync(url);

            if (content == "null")
                return null;

            return JsonSerializer.Deserialize<Student>(content); // returns a single student object
        }

        public async static Task<List<College>> getColleges()
        {
            try
            {
                string url = $"{Database.url}academicManagement/colleges.json?auth={Database.secret}";
                string content = await client.GetStringAsync(url); // plain text content

                if (content == "null")
                    return null;

                Dictionary<string, College> data = JsonSerializer.Deserialize<Dictionary<string, College>>(content);

                List<College> colleges = data.Values.ToList();
                return colleges;
            }
            catch (Exception ex)
            {
                // CHANGE MESSAGE THAT ALIGNS TO USER
                MessageBox.Show($"Error retrieving colleges: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async static Task<List<CollegeProgram>> getCollegePrograms()
        {
            try
            {
                string url = $"{Database.url}academicManagement/programs.json?auth={Database.secret}";
                string content = await client.GetStringAsync(url);

                if (content == "null")
                    return null;

                Dictionary<string, CollegeProgram> data = JsonSerializer.Deserialize<Dictionary<string, CollegeProgram>>(content);

                List<CollegeProgram> programs = data.Values.ToList();
                return programs;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error retrieving college programs: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        public async static Task<bool> AddStudent(Student student)
        {
            try
            {
                string url = $"{Database.url}students/{student.StudentId}.json?auth={Database.secret}";

                string json = JsonSerializer.Serialize(student);

                StringContent body = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                HttpResponseMessage response = await client.PutAsync(url, body);

                return response.IsSuccessStatusCode;
            }
            catch
            {
                return false;
            }
        }

        public async static Task<bool> UpdateStudent(Student student)
        {
            try
            {
                string url = $"{Database.url}students/{student.StudentId}.json?auth={Database.secret}";

                string json = JsonSerializer.Serialize(student);

                StringContent body = new StringContent(
                    json,
                    Encoding.UTF8,
                    "application/json");

                HttpResponseMessage response = await client.PutAsync(url, body);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error updating student: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }

        public async static Task<bool> DeleteStudent(string studentId)
        {
            try
            {
                string url = $"{Database.url}students/{studentId}.json?auth={Database.secret}";

                HttpResponseMessage response = await client.DeleteAsync(url);

                return response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Error deleting student: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);

                return false;
            }
        }
    }
}
