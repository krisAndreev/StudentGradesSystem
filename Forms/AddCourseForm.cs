//Kristiyan Dimitrov Andreev F112771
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
using System.Xml.Linq;

namespace StudentGrades.Forms
{
    public partial class AddCourseForm : Form
    {
        private GradeCourseForm gradeCourseFormLocal;
        public AddCourseForm(GradeCourseForm _gradeForm)
        {
            InitializeComponent();
            gradeCourseFormLocal = _gradeForm;
        }

        //Clears textboxes
        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        //Add a new course event handler
        private void AddButton_Click(object sender, EventArgs e)
        {
            string courseNumber = CourseNumText.Text.Trim();
            string courseName = CourseNameText.Text.Trim();
            int year = int.Parse(YearOfCourseComboBox.SelectedItem.ToString());
            int maxGrades = int.Parse(MaxGradesComboBox.SelectedItem.ToString());

            if (CourseService.AddCourse(courseNumber, courseName, year, maxGrades, out string error))
            {
                MessageBox.Show("Course added");
                ClearFields();
                gradeCourseFormLocal.RefreshData();
            }
            else
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

        }

        //Load values for combo boxes
        private void AddCourseForm_Load(object sender, EventArgs e)
        {
            YearOfCourseComboBox.Items.Clear();
            YearOfCourseComboBox.Items.Add(1);
            YearOfCourseComboBox.Items.Add(2);
            YearOfCourseComboBox.Items.Add(3);
            YearOfCourseComboBox.Items.Add(4);

            YearOfCourseComboBox.SelectedIndex = 0;

            MaxGradesComboBox.Items.Clear();
            MaxGradesComboBox.Items.Add(1);
            MaxGradesComboBox.Items.Add(2);
            MaxGradesComboBox.Items.Add(3);
            MaxGradesComboBox.Items.Add(4);
            MaxGradesComboBox.Items.Add(5);
            MaxGradesComboBox.Items.Add(6);

            MaxGradesComboBox.SelectedIndex = 0;
        }

        private void ClearFields()
        {
            CourseNumText.Text = string.Empty;
            CourseNameText.Text = string.Empty;

            if (YearOfCourseComboBox.Items.Count > 0)
                YearOfCourseComboBox.SelectedIndex = 0;
        }

    }
}
