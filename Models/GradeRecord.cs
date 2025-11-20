//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Models
{
    internal class GradeRecord : IGradeRecord
    {
        public IStudent Student { get; set; }
        public ICourse Course { get; set; }
        public int GradeIndex { get; set; }
        public double Grade { get; set; }

        //Constructor for grade object
        public GradeRecord(IStudent student, ICourse course, int gradeIndex, int grade)
        {
            Student = student ?? throw new ArgumentNullException(nameof(student));
            Course = course ?? throw new ArgumentNullException(nameof(course));
            GradeIndex = gradeIndex;
            Grade = grade;
        }

        //Override toString function to format the display of grades
        public override string ToString()
        {
            return $"{Student?.FacultyNumber} - {Course?.CourseNumber} [{GradeIndex}] = {Grade}";
        }
    }
}

