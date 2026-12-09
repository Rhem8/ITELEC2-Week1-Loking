namespace Week3_Prototype
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lblStudentName = new Label();
            txtName = new TextBox();
            btnAdd = new Button();
            lblQueue = new Label();
            lstQueue = new ListBox();
            btnRemove = new Button();
            lblStatus = new Label();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblStudentName
            // 
            lblStudentName.AutoSize = true;
            lblStudentName.Location = new Point(83, 113);
            lblStudentName.Name = "lblStudentName";
            lblStudentName.Size = new Size(129, 25);
            lblStudentName.TabIndex = 0;
            lblStudentName.Text = "Student Name:";
            // 
            // txtName
            // 
            txtName.Location = new Point(83, 147);
            txtName.Name = "txtName";
            txtName.Size = new Size(273, 31);
            txtName.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(83, 184);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(121, 34);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Student";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click_1;
            // 
            // lblQueue
            // 
            lblQueue.AutoSize = true;
            lblQueue.Location = new Point(417, 113);
            lblQueue.Name = "lblQueue";
            lblQueue.Size = new Size(134, 25);
            lblQueue.TabIndex = 3;
            lblQueue.Text = "Student Queue:";
            // 
            // lstQueue
            // 
            lstQueue.FormattingEnabled = true;
            lstQueue.Location = new Point(417, 145);
            lstQueue.Name = "lstQueue";
            lstQueue.Size = new Size(273, 129);
            lstQueue.TabIndex = 4;
            // 
            // btnRemove
            // 
            btnRemove.Location = new Point(417, 280);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(241, 34);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Remove Selected Student";
            btnRemove.UseVisualStyleBackColor = true;
            btnRemove.Click += btnRemove_Click_1;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(324, 438);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(117, 25);
            lblStatus.TabIndex = 6;
            lblStatus.Text = "Status: Ready";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(50, 33);
            label1.Name = "label1";
            label1.Size = new Size(680, 43);
            label1.TabIndex = 7;
            label1.Text = "Student Queue Management System";
            label1.Click += label1_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.InactiveCaption;
            ClientSize = new Size(778, 494);
            Controls.Add(label1);
            Controls.Add(lblStatus);
            Controls.Add(btnRemove);
            Controls.Add(lstQueue);
            Controls.Add(lblQueue);
            Controls.Add(btnAdd);
            Controls.Add(txtName);
            Controls.Add(lblStudentName);
            Name = "Form1";
            Text = "Student Queue Management System";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblStudentName;
        private TextBox txtName;
        private Button btnAdd;
        private Label lblQueue;
        private ListBox lstQueue;
        private Button btnRemove;
        private Label lblStatus;
        private Label label1;
    }
}
