//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Data;
using StudentGrades.Interfaces;
using StudentGrades.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Services
{
    public static class StudentService
    {
        public static bool AddStudent(string facultyNumber, string name, int year, out string error)
        {
            //Validate record before adding the course
            error = null;
            if (string.IsNullOrWhiteSpace(facultyNumber)) { error = "Faculty number required."; return false; }
            if (string.IsNullOrWhiteSpace(name)) { error = "Name required."; return false; }
            if (year < 1 || year > 4) { error = "Year must be 1-4."; return false; }

            //Uniqueness check
            if (Database.Students.Any(s => s.FacultyNumber == facultyNumber))
            {
                error = "A student with that faculty number already exists.";
                return false;
            }

            //Add the student if validation passes
            var student = new Student(facultyNumber, name, year);
            Database.AddStudent(student);
            return true;
        }

        //Method for getting the student by the faculty num
        public static IStudent GetByFacultyNumber(string facultyNumber)
        {
            return Database.Students.FirstOrDefault(s => s.FacultyNumber == facultyNumber);
        }

        //Method for getting student by the year of study
        public static IStudent[] GetByYear(int year)
        {
            return Database.Students.Where(s => s.StudyYear == year).ToArray();
        }
    }
}
