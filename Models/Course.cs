//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Models
{
    internal class Course : ICourse
    {
        public string CourseNumber { get; set; }
        public string CourseName { get; set; }
        public int Year { get; set; }
        public int MaxGrades { get; set; }

        //Constructor for course object
        public Course(string courseNumber, string courseName, int year, int maxGrades)
        {
            CourseNumber = courseNumber ?? throw new ArgumentNullException(nameof(courseNumber));
            CourseName = courseName ?? throw new ArgumentNullException(nameof(courseName));
            Year = year;    
            MaxGrades = maxGrades;
        }

        //Override toString function to format the display of courses
        public override string ToString() => $"{CourseNumber} - {CourseName} (Year {Year})";
    }
}
