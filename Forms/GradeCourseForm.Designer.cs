namespace StudentGrades
{
    partial class GradeCourseForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.ChooseCourse = new System.Windows.Forms.Label();
            this.CourseComboBox = new System.Windows.Forms.ComboBox();
            this.SetupCoursesButton = new System.Windows.Forms.Button();
            this.AddStudentButton = new System.Windows.Forms.Button();
            this.AddCourseButton = new System.Windows.Forms.Button();
            this.CourseGradesGrid = new System.Windows.Forms.DataGridView();
            this.FacultyNum = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.StudentName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.CourseGradesGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // ChooseCourse
            // 
            this.ChooseCourse.AutoSize = true;
            this.ChooseCourse.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ChooseCourse.Location = new System.Drawing.Point(12, 42);
            this.ChooseCourse.Name = "ChooseCourse";
            this.ChooseCourse.Size = new System.Drawing.Size(112, 16);
            this.ChooseCourse.TabIndex = 0;
            this.ChooseCourse.Text = "Choose a course:";
            // 
            // CourseComboBox
            // 
            this.CourseComboBox.FormattingEnabled = true;
            this.CourseComboBox.Location = new System.Drawing.Point(15, 61);
            this.CourseComboBox.Name = "CourseComboBox";
            this.CourseComboBox.Size = new System.Drawing.Size(238, 21);
            this.CourseComboBox.TabIndex = 1;
            this.CourseComboBox.SelectedIndexChanged += new System.EventHandler(this.CourseComboBox_SelectedIndexChanged);
            // 
            // SetupCoursesButton
            // 
            this.SetupCoursesButton.Location = new System.Drawing.Point(658, 12);
            this.SetupCoursesButton.Name = "SetupCoursesButton";
            this.SetupCoursesButton.Size = new System.Drawing.Size(130, 23);
            this.SetupCoursesButton.TabIndex = 3;
            this.SetupCoursesButton.Text = "Edit year program";
            this.SetupCoursesButton.UseVisualStyleBackColor = true;
            this.SetupCoursesButton.Click += new System.EventHandler(this.SetupCourses_Click);
            // 
            // AddStudentButton
            // 
            this.AddStudentButton.Location = new System.Drawing.Point(522, 12);
            this.AddStudentButton.Name = "AddStudentButton";
            this.AddStudentButton.Size = new System.Drawing.Size(130, 23);
            this.AddStudentButton.TabIndex = 4;
            this.AddStudentButton.Text = "Add students";
            this.AddStudentButton.UseVisualStyleBackColor = true;
            this.AddStudentButton.Click += new System.EventHandler(this.AddStudent_Click);
            // 
            // AddCourseButton
            // 
            this.AddCourseButton.Location = new System.Drawing.Point(386, 12);
            this.AddCourseButton.Name = "AddCourseButton";
            this.AddCourseButton.Size = new System.Drawing.Size(130, 23);
            this.AddCourseButton.TabIndex = 5;
            this.AddCourseButton.Text = "Add course";
            this.AddCourseButton.UseVisualStyleBackColor = true;
            this.AddCourseButton.Click += new System.EventHandler(this.button3_Click);
            // 
            // CourseGradesGrid
            // 
            this.CourseGradesGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.CourseGradesGrid.BackgroundColor = System.Drawing.SystemColors.Control;
            this.CourseGradesGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.CourseGradesGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.FacultyNum,
            this.StudentName});
            this.CourseGradesGrid.Location = new System.Drawing.Point(15, 117);
            this.CourseGradesGrid.Name = "CourseGradesGrid";
            this.CourseGradesGrid.RowHeadersWidth = 60;
            this.CourseGradesGrid.Size = new System.Drawing.Size(776, 437);
            this.CourseGradesGrid.TabIndex = 6;
            this.CourseGradesGrid.CellLeave += new System.Windows.Forms.DataGridViewCellEventHandler(this.CourseGradesGrid_CellLeave);
            // 
            // FacultyNum
            // 
            this.FacultyNum.HeaderText = "Faculty number";
            this.FacultyNum.Name = "FacultyNum";
            this.FacultyNum.ReadOnly = true;
            // 
            // StudentName
            // 
            this.StudentName.HeaderText = "Student name";
            this.StudentName.Name = "StudentName";
            this.StudentName.ReadOnly = true;
            // 
            // GradeCourseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(803, 566);
            this.Controls.Add(this.CourseGradesGrid);
            this.Controls.Add(this.AddCourseButton);
            this.Controls.Add(this.AddStudentButton);
            this.Controls.Add(this.SetupCoursesButton);
            this.Controls.Add(this.CourseComboBox);
            this.Controls.Add(this.ChooseCourse);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "GradeCourseForm";
            this.Text = "Course grade";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.CourseGradesGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label ChooseCourse;
        private System.Windows.Forms.ComboBox CourseComboBox;
        private System.Windows.Forms.Button SetupCoursesButton;
        private System.Windows.Forms.Button AddStudentButton;
        private System.Windows.Forms.Button AddCourseButton;
        private System.Windows.Forms.DataGridView CourseGradesGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn FacultyNum;
        private System.Windows.Forms.DataGridViewTextBoxColumn StudentName;
    }
}

