//Kristiyan Dimitrov Andreev F112771
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Interfaces
{
    public interface IStudent
    {
        string FacultyNumber { get; }
        string Name { get; }
        int StudyYear { get; }
    }
}
