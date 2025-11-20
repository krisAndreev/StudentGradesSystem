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
    public static class CourseService
    {
        public static bool AddCourse(string courseNumber, string courseName, int year, int maxGrades, out string error)
        {
            //Validate record before adding the course
            error = null;
            if (string.IsNullOrWhiteSpace(courseNumber)) { error = "Course number required."; return false; }
            if (string.IsNullOrWhiteSpace(courseName)) { error = "Course name required."; return false; }
            if (year < 1 || year > 4) { error = "Year must be 1-4."; return false; }
            if (maxGrades < 1 || maxGrades > 6) { error = "Max grades must be 1-6."; return false; }

            //Validate uniqueness based on courseNumber
            if (Database.Courses.Any(c => c.CourseNumber == courseNumber))
            {
                error = "A course with that number already exists.";
                return false;
            }

            //Add the course if the record passes the validation
            var course = new Course(courseNumber, courseName, year, maxGrades);
            Database.AddCourse(course);
            return true;
        }

        //Method for getting all courses
        public static ICourse[] GetAll() => Database.Courses.ToArray();
    }
}
