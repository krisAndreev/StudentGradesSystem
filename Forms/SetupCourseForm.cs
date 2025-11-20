//Kristiyan Dimitrov Andreev F112771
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

namespace StudentGrades.Forms
{
    public partial class SetupCourseForm : Form
    {
        public SetupCourseForm()
        {
            InitializeComponent();
        }

        private void SetupCourse_Load(object sender, EventArgs e)
        {
            //Extract courses
            CourseNumComboBox.Items.Clear();
            foreach (var c in CourseService.GetAll())
                CourseNumComboBox.Items.Add(c);

            if (CourseNumComboBox.Items.Count > 0)
                CourseNumComboBox.SelectedIndex = 0;

            //Add fixed values for combo box
            YearOfStudyComboBox.Items.Clear();
            YearOfStudyComboBox.Items.Add(1);
            YearOfStudyComboBox.Items.Add(2);
            YearOfStudyComboBox.Items.Add(3);
            YearOfStudyComboBox.Items.Add(4);

            YearOfStudyComboBox.SelectedIndex = 0; // default to 1
        }

        //Clear textboxes and combo boxes
        private void ClearFields()
        {
            CourseNumComboBox.Text = string.Empty;

            if (YearOfStudyComboBox.Items.Count > 0)
                YearOfStudyComboBox.SelectedIndex = 0;
        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void OkButton_Click(object sender, EventArgs e)
        {
            if (CourseNumComboBox.SelectedItem == null || YearOfStudyComboBox.SelectedItem == null)
                return;

            //Get selected course and year
            var selectedCourse = (Course)CourseNumComboBox.SelectedItem;
            int selectedYear = (int)YearOfStudyComboBox.SelectedItem;

            //Update the course’s year
            selectedCourse.Year = selectedYear;

            MessageBox.Show($"Course {selectedCourse.CourseName} is now assigned to year {selectedYear}.");

            //Refresh ComboBox to show updated year
            int index = CourseNumComboBox.SelectedIndex;
            CourseNumComboBox.Items[index] = selectedCourse;
            CourseNumComboBox.SelectedIndex = index;
        }
    }
}
