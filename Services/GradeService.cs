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
    public static class GradeService
    {
        //Add or update a grade - if grade exists for student & course - update it
        public static void AddOrUpdateGrade(IStudent student, ICourse course, int gradeIndex, int gradeValue)
        {
            //Try to find matching grade record
            for (int i = 0; i < Database.Grades.Length; i++)
            {
                var g = Database.Grades[i];

                if (g.Student.FacultyNumber == student.FacultyNumber &&
                    g.Course.CourseNumber == course.CourseNumber &&
                    g.GradeIndex == gradeIndex)
                {
                    //Update existing
                    Database.UpdateGradeAt(i, new GradeRecord(student, course, gradeIndex, gradeValue));
                    return;
                }
            }

            //If not found add new grade
            Database.AddGrade(new GradeRecord(student, course, gradeIndex, gradeValue));
        }

        public static IGradeRecord GetGrade(IStudent student, ICourse course, int gradeIndex)
        {
            return Database.Grades.FirstOrDefault(g =>
                g.Student.FacultyNumber == student.FacultyNumber &&
                g.Course.CourseNumber == course.CourseNumber &&
                g.GradeIndex == gradeIndex);
        }

        // Set grade strictly by gradeIndex
        public static void SetGradeAt(IStudent student, ICourse course, int gradeIndex, int gradeValue)
        {
            //Look for existing record
            var existing = Database.Grades.FirstOrDefault(g =>
                g.Student.FacultyNumber == student.FacultyNumber &&
                g.Course.CourseNumber == course.CourseNumber &&
                g.GradeIndex == gradeIndex);

            //Update if exists
            if (existing != null)
            {
                existing.Grade = gradeValue;
                return;
            }

            //Create a new grade record
            Database.AddGrade(new GradeRecord(student, course, gradeIndex, gradeValue));
        }
    }
}
