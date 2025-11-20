//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Data
{
    public static class Database
    {
        public static IStudent[] Students = new IStudent[0];
        public static ICourse[] Courses = new ICourse[0];
        public static IGradeRecord[] Grades = new IGradeRecord[0];

        // Students
        public static void AddStudent(IStudent s)
        {
            Array.Resize(ref Students, Students.Length + 1);
            Students[Students.Length - 1] = s;
        }

        // Courses
        public static void AddCourse(ICourse c)
        {
            Array.Resize(ref Courses, Courses.Length + 1);
            Courses[Courses.Length - 1] = c;
        }

        // Grades
        public static void AddGrade(IGradeRecord gr)
        {
            Array.Resize(ref Grades, Grades.Length + 1);
            Grades[Grades.Length - 1] = gr;
        }

        // Replace Grades array entry at index (helpful for update)
        public static void UpdateGradeAt(int index, IGradeRecord gr)
        {
            if (index >= 0 && index < Grades.Length) Grades[index] = gr;
        }
    }

}
