using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Text.Json.Serialization;

namespace Team1_Final_Project
{
    public class Student
    {
        public string StudentId {  get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string MiddleName { get; set; }
        public string Sex { get; set; }
        public DateOnly BirthDate { get; set; }
        public string Email { get; set; }
        public string ContactNumber { get; set; }
        [Browsable(false)]
        public FullAddress Address { get; set; } = new();

        [JsonIgnore]
        public string AddressLine
        {
            get => Address.AddressLine;
            set => Address.AddressLine = value;
        }
        [JsonIgnore]
        public string Barangay
        {
            get => Address.Barangay;
            set => Address.Barangay = value;
        }
        [JsonIgnore]
        public string City
        {
            get => Address.City;
            set => Address.City = value;
        }
        [JsonIgnore]
        public string Province
        {
            get => Address.Province;
            set => Address.Province = value;
        }
        [JsonIgnore]
        public string PostalCode
        {
            get => Address.PostalCode;
            set => Address.PostalCode = value;
        }
        public string CollegeId { get; set; }
        [JsonIgnore]
        public string CollegeName { get; set; }
        public string ProgramId { get; set; }
        [JsonIgnore]
        public string ProgramName { get; set; }
        public int YearLevel { get; set; }
        public string Status { get; set; }
        public DateTime DateRegistered { get; set; }
    }

    public class FullAddress
    {
        public string AddressLine { get; set; }
        public string Barangay { get; set; }
        public string City { get; set; }
        public string Province { get; set; }
        public string PostalCode { get; set; }
    }

    public class College
    {
        public string CollegeId { get; set; }
        public string CollegeName { get; set; }
    }

    public class CollegeProgram
    {
        public string ProgramId { get; set; }
        public string ProgramName { get; set; }
        public string CollegeId { get; set; }
    }
}
