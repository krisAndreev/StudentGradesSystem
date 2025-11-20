namespace StudentGrades.Forms
{
    partial class AddCourseForm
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
            this.AddButton = new System.Windows.Forms.Button();
            this.YearOfCourseComboBox = new System.Windows.Forms.ComboBox();
            this.CourseNameText = new System.Windows.Forms.TextBox();
            this.CourseNumText = new System.Windows.Forms.TextBox();
            this.YearOfCourseLabel = new System.Windows.Forms.Label();
            this.CourseNameLabel = new System.Windows.Forms.Label();
            this.CourseNumLabel = new System.Windows.Forms.Label();
            this.AddCourseTitle = new System.Windows.Forms.Label();
            this.MaxGradesComboBox = new System.Windows.Forms.ComboBox();
            this.MaxGrades = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // ClearButton
            // 
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearButton.Location = new System.Drawing.Point(223, 278);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 18;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // AddButton
            // 
            this.AddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddButton.Location = new System.Drawing.Point(304, 278);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 23);
            this.AddButton.TabIndex = 17;
            this.AddButton.Text = "Add";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // YearOfCourseComboBox
            // 
            this.YearOfCourseComboBox.FormattingEnabled = true;
            this.YearOfCourseComboBox.Location = new System.Drawing.Point(16, 216);
            this.YearOfCourseComboBox.Name = "YearOfCourseComboBox";
            this.YearOfCourseComboBox.Size = new System.Drawing.Size(103, 21);
            this.YearOfCourseComboBox.TabIndex = 16;
            // 
            // CourseNameText
            // 
            this.CourseNameText.Location = new System.Drawing.Point(16, 159);
            this.CourseNameText.Name = "CourseNameText";
            this.CourseNameText.Size = new System.Drawing.Size(361, 20);
            this.CourseNameText.TabIndex = 15;
            // 
            // CourseNumText
            // 
            this.CourseNumText.Location = new System.Drawing.Point(16, 103);
            this.CourseNumText.Name = "CourseNumText";
            this.CourseNumText.Size = new System.Drawing.Size(361, 20);
            this.CourseNumText.TabIndex = 14;
            // 
            // YearOfCourseLabel
            // 
            this.YearOfCourseLabel.AutoSize = true;
            this.YearOfCourseLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.YearOfCourseLabel.Location = new System.Drawing.Point(12, 192);
            this.YearOfCourseLabel.Name = "YearOfCourseLabel";
            this.YearOfCourseLabel.Size = new System.Drawing.Size(117, 20);
            this.YearOfCourseLabel.TabIndex = 13;
            this.YearOfCourseLabel.Text = "Year of course:";
            // 
            // CourseNameLabel
            // 
            this.CourseNameLabel.AutoSize = true;
            this.CourseNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CourseNameLabel.Location = new System.Drawing.Point(12, 136);
            this.CourseNameLabel.Name = "CourseNameLabel";
            this.CourseNameLabel.Size = new System.Drawing.Size(108, 20);
            this.CourseNameLabel.TabIndex = 12;
            this.CourseNameLabel.Text = "Course name:";
            // 
            // CourseNumLabel
            // 
            this.CourseNumLabel.AutoSize = true;
            this.CourseNumLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.CourseNumLabel.Location = new System.Drawing.Point(12, 79);
            this.CourseNumLabel.Name = "CourseNumLabel";
            this.CourseNumLabel.Size = new System.Drawing.Size(122, 20);
            this.CourseNumLabel.TabIndex = 11;
            this.CourseNumLabel.Text = "Course number:";
            // 
            // AddCourseTitle
            // 
            this.AddCourseTitle.AutoSize = true;
            this.AddCourseTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddCourseTitle.Location = new System.Drawing.Point(70, 25);
            this.AddCourseTitle.Name = "AddCourseTitle";
            this.AddCourseTitle.Size = new System.Drawing.Size(230, 31);
            this.AddCourseTitle.TabIndex = 10;
            this.AddCourseTitle.Text = "Add a new course";
            // 
            // MaxGradesComboBox
            // 
            this.MaxGradesComboBox.FormattingEnabled = true;
            this.MaxGradesComboBox.Location = new System.Drawing.Point(16, 275);
            this.MaxGradesComboBox.Name = "MaxGradesComboBox";
            this.MaxGradesComboBox.Size = new System.Drawing.Size(103, 21);
            this.MaxGradesComboBox.TabIndex = 20;
            // 
            // MaxGrades
            // 
            this.MaxGrades.AutoSize = true;
            this.MaxGrades.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.MaxGrades.Location = new System.Drawing.Point(12, 251);
            this.MaxGrades.Name = "MaxGrades";
            this.MaxGrades.Size = new System.Drawing.Size(95, 20);
            this.MaxGrades.TabIndex = 19;
            this.MaxGrades.Text = "Max grades:";
            // 
            // AddCourseForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(397, 328);
            this.Controls.Add(this.MaxGradesComboBox);
            this.Controls.Add(this.MaxGrades);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.YearOfCourseComboBox);
            this.Controls.Add(this.CourseNameText);
            this.Controls.Add(this.CourseNumText);
            this.Controls.Add(this.YearOfCourseLabel);
            this.Controls.Add(this.CourseNameLabel);
            this.Controls.Add(this.CourseNumLabel);
            this.Controls.Add(this.AddCourseTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddCourseForm";
            this.Text = "AddCourseForm";
            this.Load += new System.EventHandler(this.AddCourseForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ClearButton;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.ComboBox YearOfCourseComboBox;
        private System.Windows.Forms.TextBox CourseNameText;
        private System.Windows.Forms.TextBox CourseNumText;
        private System.Windows.Forms.Label YearOfCourseLabel;
        private System.Windows.Forms.Label CourseNameLabel;
        private System.Windows.Forms.Label CourseNumLabel;
        private System.Windows.Forms.Label AddCourseTitle;
        private System.Windows.Forms.ComboBox MaxGradesComboBox;
        private System.Windows.Forms.Label MaxGrades;
    }
}