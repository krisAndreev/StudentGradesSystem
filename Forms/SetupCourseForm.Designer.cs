namespace StudentGrades.Forms
{
    partial class SetupCourseForm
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
            this.ClearButton = new System.Windows.Forms.Button();
            this.OkButton = new System.Windows.Forms.Button();
            this.YearOfStudyComboBox = new System.Windows.Forms.ComboBox();
            this.YearOfStudyLabel = new System.Windows.Forms.Label();
            this.StudentFnumLabel = new System.Windows.Forms.Label();
            this.AddStudentsTitle = new System.Windows.Forms.Label();
            this.CourseNumComboBox = new System.Windows.Forms.ComboBox();
            this.SuspendLayout();
            // 
            // ClearButton
            // 
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearButton.Location = new System.Drawing.Point(208, 181);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 18;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // OkButton
            // 
            this.OkButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.OkButton.Location = new System.Drawing.Point(289, 181);
            this.OkButton.Name = "OkButton";
            this.OkButton.Size = new System.Drawing.Size(75, 23);
            this.OkButton.TabIndex = 17;
            this.OkButton.Text = "Ok";
            this.OkButton.UseVisualStyleBackColor = false;
            this.OkButton.Click += new System.EventHandler(this.OkButton_Click);
            // 
            // YearOfStudyComboBox
            // 
            this.YearOfStudyComboBox.FormattingEnabled = true;
            this.YearOfStudyComboBox.Location = new System.Drawing.Point(20, 183);
            this.YearOfStudyComboBox.Name = "YearOfStudyComboBox";
            this.YearOfStudyComboBox.Size = new System.Drawing.Size(103, 21);
            this.YearOfStudyComboBox.TabIndex = 16;
            // 
            // YearOfStudyLabel
            // 
            this.YearOfStudyLabel.AutoSize = true;
            this.YearOfStudyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.YearOfStudyLabel.Location = new System.Drawing.Point(16, 160);
            this.YearOfStudyLabel.Name = "YearOfStudyLabel";
            this.YearOfStudyLabel.Size = new System.Drawing.Size(107, 20);
            this.YearOfStudyLabel.TabIndex = 13;
            this.YearOfStudyLabel.Text = "Year of study:";
            // 
            // StudentFnumLabel
            // 
            this.StudentFnumLabel.AutoSize = true;
            this.StudentFnumLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StudentFnumLabel.Location = new System.Drawing.Point(16, 88);
            this.StudentFnumLabel.Name = "StudentFnumLabel";
            this.StudentFnumLabel.Size = new System.Drawing.Size(122, 20);
            this.StudentFnumLabel.TabIndex = 11;
            this.StudentFnumLabel.Text = "Course number:";
            // 
            // AddStudentsTitle
            // 
            this.AddStudentsTitle.AutoSize = true;
            this.AddStudentsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddStudentsTitle.Location = new System.Drawing.Point(95, 25);
            this.AddStudentsTitle.Name = "AddStudentsTitle";
            this.AddStudentsTitle.Size = new System.Drawing.Size(188, 31);
            this.AddStudentsTitle.TabIndex = 10;
            this.AddStudentsTitle.Text = "Setup courses";
            // 
            // CourseNumComboBox
            // 
            this.CourseNumComboBox.FormattingEnabled = true;
            this.CourseNumComboBox.Location = new System.Drawing.Point(20, 111);
            this.CourseNumComboBox.Name = "CourseNumComboBox";
            this.CourseNumComboBox.Size = new System.Drawing.Size(118, 21);
            this.CourseNumComboBox.TabIndex = 19;
            // 
            // SetupCourseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 244);
            this.Controls.Add(this.CourseNumComboBox);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.OkButton);
            this.Controls.Add(this.YearOfStudyComboBox);
            this.Controls.Add(this.YearOfStudyLabel);
            this.Controls.Add(this.StudentFnumLabel);
            this.Controls.Add(this.AddStudentsTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SetupCourseForm";
            this.Text = "SetupCourse";
            this.Load += new System.EventHandler(this.SetupCourse_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button OkButton;
        private System.Windows.Forms.ComboBox YearOfStudyComboBox;
        private System.Windows.Forms.Label YearOfStudyLabel;
        private System.Windows.Forms.Label StudentFnumLabel;
        private System.Windows.Forms.Label AddStudentsTitle;
        private System.Windows.Forms.ComboBox CourseNumComboBox;
    }
}