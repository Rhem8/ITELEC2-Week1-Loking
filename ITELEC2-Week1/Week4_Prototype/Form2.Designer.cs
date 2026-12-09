namespace Week4_Prototype
{
    partial class Form2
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
            lblStudentId = new Label();
            lblFullName = new Label();
            lblCourse = new Label();
            lblYearLevel = new Label();
            txtStudentId = new TextBox();
            txtFullName = new TextBox();
            txtCourse = new TextBox();
            txtYearLevel = new TextBox();
            btnAdd = new Button();
            btnGetAll = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            dgvStudents = new DataGridView();
            lblStatus = new Label();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvStudents).BeginInit();
            SuspendLayout();
            // 
            // lblStudentId
            // 
            lblStudentId.AutoSize = true;
            lblStudentId.Location = new Point(32, 69);
            lblStudentId.Name = "lblStudentId";
            lblStudentId.Size = new Size(96, 25);
            lblStudentId.TabIndex = 0;
            lblStudentId.Text = "Student ID";
            // 
            // lblFullName
            // 
            lblFullName.AutoSize = true;
            lblFullName.Location = new Point(32, 112);
            lblFullName.Name = "lblFullName";
            lblFullName.Size = new Size(86, 25);
            lblFullName.TabIndex = 1;
            lblFullName.Text = "FullName";
            // 
            // lblCourse
            // 
            lblCourse.AutoSize = true;
            lblCourse.Location = new Point(32, 149);
            lblCourse.Name = "lblCourse";
            lblCourse.Size = new Size(67, 25);
            lblCourse.TabIndex = 2;
            lblCourse.Text = "Course";
            // 
            // lblYearLevel
            // 
            lblYearLevel.AutoSize = true;
            lblYearLevel.Location = new Point(32, 189);
            lblYearLevel.Name = "lblYearLevel";
            lblYearLevel.Size = new Size(88, 25);
            lblYearLevel.TabIndex = 3;
            lblYearLevel.Text = "Year Level";
            // 
            // txtStudentId
            // 
            txtStudentId.Location = new Point(155, 66);
            txtStudentId.Name = "txtStudentId";
            txtStudentId.Size = new Size(224, 31);
            txtStudentId.TabIndex = 4;
            // 
            // txtFullName
            // 
            txtFullName.Location = new Point(155, 109);
            txtFullName.Name = "txtFullName";
            txtFullName.Size = new Size(224, 31);
            txtFullName.TabIndex = 5;
            // 
            // txtCourse
            // 
            txtCourse.Location = new Point(155, 149);
            txtCourse.Name = "txtCourse";
            txtCourse.Size = new Size(224, 31);
            txtCourse.TabIndex = 6;
            // 
            // txtYearLevel
            // 
            txtYearLevel.Location = new Point(155, 189);
            txtYearLevel.Name = "txtYearLevel";
            txtYearLevel.Size = new Size(224, 31);
            txtYearLevel.TabIndex = 7;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(32, 249);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 34);
            btnAdd.TabIndex = 8;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnGetAll
            // 
            btnGetAll.Location = new Point(176, 249);
            btnGetAll.Name = "btnGetAll";
            btnGetAll.Size = new Size(112, 34);
            btnGetAll.TabIndex = 9;
            btnGetAll.Text = "Get All";
            btnGetAll.UseVisualStyleBackColor = true;
            btnGetAll.Click += btnGetAll_Click;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(32, 302);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(112, 34);
            btnUpdate.TabIndex = 10;
            btnUpdate.Text = "Update";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(176, 302);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 34);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // dgvStudents
            // 
            dgvStudents.AllowUserToAddRows = false;
            dgvStudents.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStudents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStudents.Location = new Point(404, 58);
            dgvStudents.MultiSelect = false;
            dgvStudents.Name = "dgvStudents";
            dgvStudents.ReadOnly = true;
            dgvStudents.RowHeadersWidth = 62;
            dgvStudents.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStudents.Size = new Size(360, 225);
            dgvStudents.TabIndex = 12;
            dgvStudents.SelectionChanged += dgvStudents_SelectionChanged;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(320, 370);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(117, 25);
            lblStatus.TabIndex = 13;
            lblStatus.Text = "Status: Ready";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Verdana", 14F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(176, 12);
            label1.Name = "label1";
            label1.Size = new Size(483, 34);
            label1.TabIndex = 14;
            label1.Text = "Student Management System";
            // 
            // Form2
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(800, 418);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(dgvStudents);
            Controls.Add(btnDelete);
            Controls.Add(btnUpdate);
            Controls.Add(btnGetAll);
            Controls.Add(btnAdd);
            Controls.Add(txtYearLevel);
            Controls.Add(txtCourse);
            Controls.Add(txtFullName);
            Controls.Add(txtStudentId);
            Controls.Add(lblYearLevel);
            Controls.Add(lblCourse);
            Controls.Add(lblFullName);
            Controls.Add(lblStudentId);
            Name = "Form2";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Student Management System";
            ((System.ComponentModel.ISupportInitialize)dgvStudents).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentId;
        private Label lblFullName;
        private Label lblCourse;
        private Label lblYearLevel;
        private TextBox txtStudentId;
        private TextBox txtFullName;
        private TextBox txtCourse;
        private TextBox txtYearLevel;
        private Button btnAdd;
        private Button btnGetAll;
        private Button btnUpdate;
        private Button btnDelete;
        private DataGridView dgvStudents;
        private Label lblStatus;
        private Label label1;
    }
}