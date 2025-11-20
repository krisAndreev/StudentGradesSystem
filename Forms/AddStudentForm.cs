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
    public partial class AddStudentForm : Form
    {
        private GradeCourseForm gradeCourseFormLocal;
        public AddStudentForm(GradeCourseForm _gradeForm)
        {
            InitializeComponent();
            gradeCourseFormLocal = _gradeForm;
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void ClearButton_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        //Add a new student event handler
        private void AddButton_Click(object sender, EventArgs e)
        {
            string fn = StudentFnumText.Text.Trim();
            string name = StudentNameText.Text.Trim();
            int year = int.Parse(YearOfStudyComboBox.SelectedItem.ToString());

            if (StudentService.AddStudent(fn, name, year, out string error))
            {
                MessageBox.Show("Student added");
                ClearFields();

                //Refresh main form
                gradeCourseFormLocal.RefreshData();
            }
            else
            {
                MessageBox.Show(error, "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void AddStudentForm_Load(object sender, EventArgs e)
        {
            YearOfStudyComboBox.Items.Clear();
            YearOfStudyComboBox.Items.Add(1);
            YearOfStudyComboBox.Items.Add(2);
            YearOfStudyComboBox.Items.Add(3);
            YearOfStudyComboBox.Items.Add(4);

            YearOfStudyComboBox.SelectedIndex = 0; // default to 1
        }

        private void ClearFields()
        {
            StudentFnumText.Text = string.Empty;
            StudentNameText.Text = string.Empty;

            if (YearOfStudyComboBox.Items.Count > 0)
                YearOfStudyComboBox.SelectedIndex = 0;
        }
    }
}
