namespace StudentGrades.Forms
{
    partial class AddStudentForm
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
            this.AddStudentsTitle = new System.Windows.Forms.Label();
            this.StudentFnumLabel = new System.Windows.Forms.Label();
            this.StudentNameLabel = new System.Windows.Forms.Label();
            this.YearOfStudyLabel = new System.Windows.Forms.Label();
            this.StudentFnumText = new System.Windows.Forms.TextBox();
            this.StudentNameText = new System.Windows.Forms.TextBox();
            this.YearOfStudyComboBox = new System.Windows.Forms.ComboBox();
            this.AddButton = new System.Windows.Forms.Button();
            this.ClearButton = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // AddStudentsTitle
            // 
            this.AddStudentsTitle.AutoSize = true;
            this.AddStudentsTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddStudentsTitle.Location = new System.Drawing.Point(69, 34);
            this.AddStudentsTitle.Name = "AddStudentsTitle";
            this.AddStudentsTitle.Size = new System.Drawing.Size(238, 31);
            this.AddStudentsTitle.TabIndex = 0;
            this.AddStudentsTitle.Text = "Add a new student";
            this.AddStudentsTitle.Click += new System.EventHandler(this.label1_Click);
            // 
            // StudentFnumLabel
            // 
            this.StudentFnumLabel.AutoSize = true;
            this.StudentFnumLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StudentFnumLabel.Location = new System.Drawing.Point(13, 100);
            this.StudentFnumLabel.Name = "StudentFnumLabel";
            this.StudentFnumLabel.Size = new System.Drawing.Size(122, 20);
            this.StudentFnumLabel.TabIndex = 1;
            this.StudentFnumLabel.Text = "Faculty number:";
            // 
            // StudentNameLabel
            // 
            this.StudentNameLabel.AutoSize = true;
            this.StudentNameLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.StudentNameLabel.Location = new System.Drawing.Point(13, 180);
            this.StudentNameLabel.Name = "StudentNameLabel";
            this.StudentNameLabel.Size = new System.Drawing.Size(138, 20);
            this.StudentNameLabel.TabIndex = 2;
            this.StudentNameLabel.Text = "Student full name:";
            // 
            // YearOfStudyLabel
            // 
            this.YearOfStudyLabel.AutoSize = true;
            this.YearOfStudyLabel.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.YearOfStudyLabel.Location = new System.Drawing.Point(13, 263);
            this.YearOfStudyLabel.Name = "YearOfStudyLabel";
            this.YearOfStudyLabel.Size = new System.Drawing.Size(107, 20);
            this.YearOfStudyLabel.TabIndex = 3;
            this.YearOfStudyLabel.Text = "Year of study:";
            // 
            // StudentFnumText
            // 
            this.StudentFnumText.Location = new System.Drawing.Point(17, 124);
            this.StudentFnumText.Name = "StudentFnumText";
            this.StudentFnumText.Size = new System.Drawing.Size(361, 20);
            this.StudentFnumText.TabIndex = 5;
            // 
            // StudentNameText
            // 
            this.StudentNameText.Location = new System.Drawing.Point(17, 203);
            this.StudentNameText.Name = "StudentNameText";
            this.StudentNameText.Size = new System.Drawing.Size(361, 20);
            this.StudentNameText.TabIndex = 6;
            // 
            // YearOfStudyComboBox
            // 
            this.YearOfStudyComboBox.FormattingEnabled = true;
            this.YearOfStudyComboBox.Location = new System.Drawing.Point(17, 287);
            this.YearOfStudyComboBox.Name = "YearOfStudyComboBox";
            this.YearOfStudyComboBox.Size = new System.Drawing.Size(103, 21);
            this.YearOfStudyComboBox.TabIndex = 7;
            // 
            // AddButton
            // 
            this.AddButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.AddButton.Location = new System.Drawing.Point(303, 287);
            this.AddButton.Name = "AddButton";
            this.AddButton.Size = new System.Drawing.Size(75, 23);
            this.AddButton.TabIndex = 8;
            this.AddButton.Text = "Add";
            this.AddButton.UseVisualStyleBackColor = false;
            this.AddButton.Click += new System.EventHandler(this.AddButton_Click);
            // 
            // ClearButton
            // 
            this.ClearButton.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.ClearButton.Location = new System.Drawing.Point(222, 287);
            this.ClearButton.Name = "ClearButton";
            this.ClearButton.Size = new System.Drawing.Size(75, 23);
            this.ClearButton.TabIndex = 9;
            this.ClearButton.Text = "Clear";
            this.ClearButton.UseVisualStyleBackColor = false;
            this.ClearButton.Click += new System.EventHandler(this.ClearButton_Click);
            // 
            // AddStudentForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(390, 339);
            this.Controls.Add(this.ClearButton);
            this.Controls.Add(this.AddButton);
            this.Controls.Add(this.YearOfStudyComboBox);
            this.Controls.Add(this.StudentNameText);
            this.Controls.Add(this.StudentFnumText);
            this.Controls.Add(this.YearOfStudyLabel);
            this.Controls.Add(this.StudentNameLabel);
            this.Controls.Add(this.StudentFnumLabel);
            this.Controls.Add(this.AddStudentsTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AddStudentForm";
            this.Text = "AddStudent";
            this.Load += new System.EventHandler(this.AddStudentForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label AddStudentsTitle;
        private System.Windows.Forms.Label StudentFnumLabel;
        private System.Windows.Forms.Label StudentNameLabel;
        private System.Windows.Forms.Label YearOfStudyLabel;
        private System.Windows.Forms.TextBox StudentFnumText;
        private System.Windows.Forms.TextBox StudentNameText;
        private System.Windows.Forms.ComboBox YearOfStudyComboBox;
        private System.Windows.Forms.Button AddButton;
        private System.Windows.Forms.Button ClearButton;
    }
}