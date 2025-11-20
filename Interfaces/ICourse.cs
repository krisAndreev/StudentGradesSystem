//Kristiyan Dimitrov Andreev F112771
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Interfaces
{
    public interface ICourse
    {
        string CourseNumber { get; }
        string CourseName { get; }
        int Year { get; }
        int MaxGrades { get; }
    }
}
