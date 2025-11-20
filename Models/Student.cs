//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Models
{
    internal class Student : IStudent
    {
        public string FacultyNumber { get; set; }
        public string Name { get; set; }
        public int StudyYear { get; set; }

        //Constructor for student object
        public Student(string facultyNumber, string name, int studyYear)
        {
            FacultyNumber = facultyNumber ?? throw new ArgumentNullException(nameof(facultyNumber));
            Name = name ?? throw new ArgumentNullException(nameof(name));
            StudyYear = studyYear;
        }

        //Override toString function to format the display of students
        public override string ToString() => $"{FacultyNumber} - {Name} (Year {StudyYear})";
    }
}
