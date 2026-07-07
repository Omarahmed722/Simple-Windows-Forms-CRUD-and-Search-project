namespace WinFormsApp1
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
            Name1 = new Label();
            txtFirstName = new TextBox();
            button1 = new Button();
            dataGridView1 = new DataGridView();
            txtLastName = new TextBox();
            txtLevel = new TextBox();
            Name2 = new Label();
            Level = new Label();
            Teacher_button = new Button();
            button_Subjects = new Button();
            btnAdd = new Button();
            btnDelete = new Button();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // Name1
            // 
            Name1.AutoSize = true;
            Name1.Location = new Point(99, 415);
            Name1.Name = "Name1";
            Name1.Size = new Size(129, 32);
            Name1.TabIndex = 0;
            Name1.Text = "First Name";
            // 
            // txtFirstName
            // 
            txtFirstName.Location = new Point(252, 402);
            txtFirstName.Multiline = true;
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(251, 61);
            txtFirstName.TabIndex = 1;
            // 
            // button1
            // 
            button1.Location = new Point(205, 598);
            button1.Name = "button1";
            button1.Size = new Size(195, 56);
            button1.TabIndex = 2;
            button1.Text = "Show Student";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(99, 48);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersWidth = 82;
            dataGridView1.Size = new Size(841, 300);
            dataGridView1.TabIndex = 3;
            // 
            // txtLastName
            // 
            txtLastName.Location = new Point(710, 402);
            txtLastName.Multiline = true;
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(251, 61);
            txtLastName.TabIndex = 4;
            // 
            // txtLevel
            // 
            txtLevel.Location = new Point(252, 491);
            txtLevel.Multiline = true;
            txtLevel.Name = "txtLevel";
            txtLevel.Size = new Size(251, 61);
            txtLevel.TabIndex = 5;
            // 
            // Name2
            // 
            Name2.AutoSize = true;
            Name2.Location = new Point(529, 415);
            Name2.Name = "Name2";
            Name2.Size = new Size(163, 32);
            Name2.TabIndex = 6;
            Name2.Text = "Secend Name";
            // 
            // Level
            // 
            Level.AutoSize = true;
            Level.Location = new Point(99, 507);
            Level.Name = "Level";
            Level.Size = new Size(69, 32);
            Level.TabIndex = 7;
            Level.Text = "Level";
            // 
            // Teacher_button
            // 
            Teacher_button.Location = new Point(436, 598);
            Teacher_button.Name = "Teacher_button";
            Teacher_button.Size = new Size(195, 56);
            Teacher_button.TabIndex = 8;
            Teacher_button.Text = "Show Teacher";
            Teacher_button.UseVisualStyleBackColor = true;
            Teacher_button.Click += Teacher_button_Click;
            // 
            // button_Subjects
            // 
            button_Subjects.Location = new Point(671, 598);
            button_Subjects.Name = "button_Subjects";
            button_Subjects.Size = new Size(195, 56);
            button_Subjects.TabIndex = 9;
            button_Subjects.Text = "Show Subjects";
            button_Subjects.UseVisualStyleBackColor = true;
            button_Subjects.Click += button_Subjects_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(205, 684);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(195, 56);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += Add4_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(436, 684);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(195, 56);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += Delete5_Click;
            // 
            // button2
            // 
            button2.Location = new Point(671, 684);
            button2.Name = "button2";
            button2.Size = new Size(195, 56);
            button2.TabIndex = 12;
            button2.Text = "all in one";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 768);
            Controls.Add(button2);
            Controls.Add(btnDelete);
            Controls.Add(btnAdd);
            Controls.Add(button_Subjects);
            Controls.Add(Teacher_button);
            Controls.Add(Level);
            Controls.Add(Name2);
            Controls.Add(txtLevel);
            Controls.Add(txtLastName);
            Controls.Add(dataGridView1);
            Controls.Add(button1);
            Controls.Add(txtFirstName);
            Controls.Add(Name1);
            Name = "Form1";
            Text = "Form1";
            Load += Form1_Load;
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Name1;
        private TextBox txtFirstName;
        private Button button1;
        private DataGridView dataGridView1;
        private TextBox txtLastName;
        private TextBox txtLevel;
        private Label Name2;
        private Label Level;
        private Button Teacher_button;
        private Button button_Subjects;
        private Button btnAdd;
        private Button btnDelete;
        private Button button2;
    }
}
