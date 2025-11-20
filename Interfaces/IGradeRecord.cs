//Kristiyan Dimitrov Andreev F112771
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StudentGrades.Interfaces
{
    public interface IGradeRecord
    {
        IStudent Student { get; }
        ICourse Course { get; }
        int GradeIndex { get; }
        double Grade { get; set; }
    }
}
