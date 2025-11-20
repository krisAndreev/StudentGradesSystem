//Kristiyan Dimitrov Andreev F112771
using StudentGrades.Forms;
using StudentGrades.Interfaces;
using StudentGrades.Models;
using StudentGrades.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentGrades
{
    public partial class GradeCourseForm : Form
    {
        public GradeCourseForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            CourseComboBox.Items.Clear();
            foreach (var c in CourseService.GetAll())
                CourseComboBox.Items.Add(c);
        }

        //Event handler for setup courses form open
        private void SetupCourses_Click(object sender, EventArgs e)
        {
            SetupCourseForm setupForm = new SetupCourseForm();
            setupForm.Show();
        }

        //Event handler for add student form open
        private void AddStudent_Click(object sender, EventArgs e)
        {
            AddStudentForm studentForm = new AddStudentForm(this);
            studentForm.Show();
        }

        //Event handler for add course form open
        private void button3_Click(object sender, EventArgs e)
        {
            AddCourseForm addCourseForm = new AddCourseForm(this);
            addCourseForm.Show();
        }

        //Event listener for change of state for course combo box
        private void CourseComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedCourse = (Course)CourseComboBox.SelectedItem;

            //Clear all columns to prepare for the new course's structure
            CourseGradesGrid.Columns.Clear();

            if (selectedCourse != null)
            {
                //Re-add the fixed columns (Faculty Number and Student Name)
                CourseGradesGrid.Columns.Add("FacultyNum", "Faculty Number");
                CourseGradesGrid.Columns.Add("StudentName", "Student Name");

                //Read-only columns
                CourseGradesGrid.Columns["FacultyNum"].ReadOnly = true;
                CourseGradesGrid.Columns["StudentName"].ReadOnly = true;

                //Dynamically add the grade columns based on the course's MaxGrades
                for (int i = 1; i <= selectedCourse.MaxGrades; i++)
                {
                    // Use a unique names for each grade
                    CourseGradesGrid.Columns.Add($"Grade{i}", $"Grade {i}");
                }

                //Load the student data and populate grades
                LoadStudentsForCourse(selectedCourse);
            }
        }


        private void LoadStudentsForCourse(ICourse course)
        {
            //if (course == null) return;

            var students = StudentService.GetByYear(course.Year);

            //Clear rows
            CourseGradesGrid.Rows.Clear();

            foreach (var s in students)
            {
                int rowIndex = CourseGradesGrid.Rows.Add(s.FacultyNumber, s.Name);

                //Fill grade columns only
                for (int col = 0; col < CourseGradesGrid.Columns.Count; col++)
                {
                    var column = CourseGradesGrid.Columns[col];

                    // Skip first two columns
                    if (!column.Name.StartsWith("Grade"))
                        continue;

                    int gradeIndex = ExtractGradeIndex(column.Name);
                    if (gradeIndex <= 0)    // invalid index → skip
                        continue;

                    // This correctly fetches the grade for this specific (student, course, index)
                    var record = GradeService.GetGrade(s, course, gradeIndex);

                    CourseGradesGrid.Rows[rowIndex].Cells[col].Value =
                        record != null ? record.Grade.ToString() : "";
                }
            }
        }

        public void RefreshData()
        {
            // Reload courses
            CourseComboBox.Items.Clear();
            foreach (var c in CourseService.GetAll())
                CourseComboBox.Items.Add(c);

            //Clear grid
            CourseGradesGrid.Rows.Clear();
        }

        //Event listener for changing the content of Grade cells
        private void CourseGradesGrid_CellLeave(object sender, DataGridViewCellEventArgs e)
        {
            if (CourseGradesGrid.IsCurrentCellDirty)
            {
                // Tell the grid to stop editing the current cell and save the value.
                CourseGradesGrid.CommitEdit(DataGridViewDataErrorContexts.Commit);
            }

            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            var column = CourseGradesGrid.Columns[e.ColumnIndex];
            if (!column.Name.StartsWith("Grade"))
                return;

            // Get grade index from column name  
            int gradeIndex = ExtractGradeIndex(column.Name);

            //Fill row for col FacultyNum
            var row = CourseGradesGrid.Rows[e.RowIndex];
            string facultyNum = row.Cells["FacultyNum"].Value?.ToString();
            if (string.IsNullOrEmpty(facultyNum)) return;

            //Fill row for col student
            var student = StudentService.GetByFacultyNumber(facultyNum);
            if (student == null) return;

            //Fill row for col course
            var course = (ICourse)CourseComboBox.SelectedItem;
            if (course == null) return;

            string cellValue = row.Cells[e.ColumnIndex].Value?.ToString();
            if (string.IsNullOrWhiteSpace(cellValue))
            {
                //GradeService.DeleteGrade(student, course, gradeIndex);
                return; 
            }

            //Numerical validation
            if (int.TryParse(cellValue, out int gradeValue))
            {
                //Outbound validation
                if (gradeValue < 2 || gradeValue > 6)
                {
                    MessageBox.Show("Grade must be between 2 and 6.");
                    row.Cells[e.ColumnIndex].Value = "";
                    return;
                }

                GradeService.AddOrUpdateGrade(student, course, gradeIndex, gradeValue);
            }
            else
            {
                MessageBox.Show("Please enter a valid numeric grade.");
                row.Cells[e.ColumnIndex].Value = "";
            }
        }

        //Extract integer from Grades
        private int ExtractGradeIndex(string columnName)
        {
            if (string.IsNullOrWhiteSpace(columnName))
                return -1;

            if (!columnName.StartsWith("Grade"))
                return -1;

            string number = columnName.Substring("Grade".Length);

            if (int.TryParse(number, out int index))
                return index;

            return -1;
        }

    }
}
