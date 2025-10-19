namespace Dashboard.Forms
{
    partial class AuthorsForm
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AuthorsForm));
            panel4 = new Panel();
            dataGridViewAuthors = new DataGridView();
            authorBindingSource1 = new BindingSource(components);
            lblAuthorsTable = new Label();
            authorBindingSource = new BindingSource(components);
            panel2 = new Panel();
            panel3 = new Panel();
            lblAdmin = new Label();
            lblUser = new Label();
            lblAuthorsUser = new Label();
            pictureBox2 = new PictureBox();
            lbl = new Label();
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            panel9 = new Panel();
            pbSignOut = new PictureBox();
            pbAuthors = new PictureBox();
            pbStudents = new PictureBox();
            pbTeachers = new PictureBox();
            pbLibrary = new PictureBox();
            pbBooks = new PictureBox();
            btnSignout = new Button();
            btnAuthors = new Button();
            btnStudents = new Button();
            btnTeachers = new Button();
            btnLibrary = new Button();
            btnBooks = new Button();
            pnlMainBoard = new Panel();
            btnDashboard = new Button();
            pictureBox3 = new PictureBox();
            lblAuthors = new Label();
            authorConfigurationBindingSource = new BindingSource(components);
            initialCreateBindingSource = new BindingSource(components);
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel9.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pbSignOut).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbAuthors).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbStudents).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbTeachers).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbLibrary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pbBooks).BeginInit();
            pnlMainBoard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)authorConfigurationBindingSource).BeginInit();
            ((System.ComponentModel.ISupportInitialize)initialCreateBindingSource).BeginInit();
            SuspendLayout();
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dataGridViewAuthors);
            panel4.Controls.Add(lblAuthorsTable);
            panel4.Location = new Point(340, 164);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(972, 504);
            panel4.TabIndex = 16;
            // 
            // dataGridViewAuthors
            // 
            dataGridViewAuthors.AllowUserToAddRows = false;
            dataGridViewAuthors.AllowUserToDeleteRows = false;
            dataGridViewAuthors.AllowUserToOrderColumns = true;
            dataGridViewAuthors.BackgroundColor = Color.White;
            dataGridViewAuthors.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewAuthors.Location = new Point(43, 108);
            dataGridViewAuthors.Name = "dataGridViewAuthors";
            dataGridViewAuthors.Size = new Size(872, 330);
            dataGridViewAuthors.TabIndex = 5;
            // 
            // authorBindingSource1
            // 
            authorBindingSource1.DataSource = typeof(Entities.Author);
            // 
            // lblAuthorsTable
            // 
            lblAuthorsTable.AutoSize = true;
            lblAuthorsTable.Font = new Font("Microsoft Sans Serif", 25F, FontStyle.Bold);
            lblAuthorsTable.Location = new Point(43, 31);
            lblAuthorsTable.Margin = new Padding(4, 0, 4, 0);
            lblAuthorsTable.Name = "lblAuthorsTable";
            lblAuthorsTable.Size = new Size(242, 39);
            lblAuthorsTable.TabIndex = 4;
            lblAuthorsTable.Text = "Authors Table";
            lblAuthorsTable.Click += label1_Click;
            // 
            // authorBindingSource
            // 
            authorBindingSource.DataSource = typeof(Entities.Author);
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(panel3);
            panel2.Controls.Add(lbl);
            panel2.Location = new Point(261, -1);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1136, 120);
            panel2.TabIndex = 15;
            // 
            // panel3
            // 
            panel3.Controls.Add(lblAdmin);
            panel3.Controls.Add(lblUser);
            panel3.Controls.Add(lblAuthorsUser);
            panel3.Controls.Add(pictureBox2);
            panel3.Location = new Point(894, 14);
            panel3.Margin = new Padding(4, 3, 4, 3);
            panel3.Name = "panel3";
            panel3.Size = new Size(215, 88);
            panel3.TabIndex = 2;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Location = new Point(100, 44);
            lblAdmin.Margin = new Padding(4, 0, 4, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(43, 15);
            lblAdmin.TabIndex = 17;
            lblAdmin.Text = "Admin";
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Location = new Point(100, 50);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(0, 15);
            lblUser.TabIndex = 3;
            // 
            // lblAuthorsUser
            // 
            lblAuthorsUser.AutoSize = true;
            lblAuthorsUser.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblAuthorsUser.Location = new Point(100, 20);
            lblAuthorsUser.Margin = new Padding(4, 0, 4, 0);
            lblAuthorsUser.Name = "lblAuthorsUser";
            lblAuthorsUser.Size = new Size(40, 16);
            lblAuthorsUser.TabIndex = 2;
            lblAuthorsUser.Text = "User";
            // 
            // pictureBox2
            // 
            pictureBox2.Image = (Image)resources.GetObject("pictureBox2.Image");
            pictureBox2.Location = new Point(19, 9);
            pictureBox2.Margin = new Padding(187, 185, 187, 185);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(70, 69);
            pictureBox2.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // lbl
            // 
            lbl.AutoSize = true;
            lbl.Font = new Font("Microsoft Sans Serif", 27F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lbl.ForeColor = Color.FromArgb(21, 29, 72);
            lbl.Location = new Point(79, 33);
            lbl.Margin = new Padding(4, 0, 4, 0);
            lbl.Name = "lbl";
            lbl.Size = new Size(202, 40);
            lbl.TabIndex = 0;
            lbl.Text = "Dashboard";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(panel9);
            panel1.Controls.Add(lblAuthors);
            panel1.Location = new Point(-1, -1);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(262, 715);
            panel1.TabIndex = 14;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(27, 14);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 17;
            pictureBox1.TabStop = false;
            // 
            // panel9
            // 
            panel9.Controls.Add(pbSignOut);
            panel9.Controls.Add(pbAuthors);
            panel9.Controls.Add(pbStudents);
            panel9.Controls.Add(pbTeachers);
            panel9.Controls.Add(pbLibrary);
            panel9.Controls.Add(pbBooks);
            panel9.Controls.Add(btnSignout);
            panel9.Controls.Add(btnAuthors);
            panel9.Controls.Add(btnStudents);
            panel9.Controls.Add(btnTeachers);
            panel9.Controls.Add(btnLibrary);
            panel9.Controls.Add(btnBooks);
            panel9.Controls.Add(pnlMainBoard);
            panel9.Location = new Point(37, 119);
            panel9.Margin = new Padding(4, 3, 4, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(177, 502);
            panel9.TabIndex = 11;
            // 
            // pbSignOut
            // 
            pbSignOut.Image = (Image)resources.GetObject("pbSignOut.Image");
            pbSignOut.Location = new Point(26, 367);
            pbSignOut.Margin = new Padding(4, 3, 4, 3);
            pbSignOut.Name = "pbSignOut";
            pbSignOut.Size = new Size(41, 40);
            pbSignOut.SizeMode = PictureBoxSizeMode.StretchImage;
            pbSignOut.TabIndex = 2;
            pbSignOut.TabStop = false;
            // 
            // pbAuthors
            // 
            pbAuthors.Image = (Image)resources.GetObject("pbAuthors.Image");
            pbAuthors.Location = new Point(26, 309);
            pbAuthors.Margin = new Padding(4, 3, 4, 3);
            pbAuthors.Name = "pbAuthors";
            pbAuthors.Size = new Size(41, 40);
            pbAuthors.SizeMode = PictureBoxSizeMode.StretchImage;
            pbAuthors.TabIndex = 2;
            pbAuthors.TabStop = false;
            // 
            // pbStudents
            // 
            pbStudents.Image = (Image)resources.GetObject("pbStudents.Image");
            pbStudents.Location = new Point(27, 252);
            pbStudents.Margin = new Padding(4, 3, 4, 3);
            pbStudents.Name = "pbStudents";
            pbStudents.Size = new Size(41, 40);
            pbStudents.SizeMode = PictureBoxSizeMode.StretchImage;
            pbStudents.TabIndex = 2;
            pbStudents.TabStop = false;
            // 
            // pbTeachers
            // 
            pbTeachers.Image = (Image)resources.GetObject("pbTeachers.Image");
            pbTeachers.Location = new Point(26, 194);
            pbTeachers.Margin = new Padding(4, 3, 4, 3);
            pbTeachers.Name = "pbTeachers";
            pbTeachers.Size = new Size(41, 40);
            pbTeachers.SizeMode = PictureBoxSizeMode.StretchImage;
            pbTeachers.TabIndex = 2;
            pbTeachers.TabStop = false;
            // 
            // pbLibrary
            // 
            pbLibrary.Image = (Image)resources.GetObject("pbLibrary.Image");
            pbLibrary.Location = new Point(26, 136);
            pbLibrary.Margin = new Padding(4, 3, 4, 3);
            pbLibrary.Name = "pbLibrary";
            pbLibrary.Size = new Size(41, 40);
            pbLibrary.SizeMode = PictureBoxSizeMode.StretchImage;
            pbLibrary.TabIndex = 2;
            pbLibrary.TabStop = false;
            // 
            // pbBooks
            // 
            pbBooks.Image = (Image)resources.GetObject("pbBooks.Image");
            pbBooks.Location = new Point(26, 78);
            pbBooks.Margin = new Padding(4, 3, 4, 3);
            pbBooks.Name = "pbBooks";
            pbBooks.Size = new Size(41, 40);
            pbBooks.SizeMode = PictureBoxSizeMode.StretchImage;
            pbBooks.TabIndex = 2;
            pbBooks.TabStop = false;
            // 
            // btnSignout
            // 
            btnSignout.FlatAppearance.BorderSize = 0;
            btnSignout.FlatStyle = FlatStyle.Flat;
            btnSignout.Font = new Font("Segoe UI", 10F);
            btnSignout.ForeColor = Color.FromArgb(21, 29, 72);
            btnSignout.Location = new Point(51, 373);
            btnSignout.Margin = new Padding(4, 3, 4, 3);
            btnSignout.Name = "btnSignout";
            btnSignout.Size = new Size(100, 35);
            btnSignout.TabIndex = 1;
            btnSignout.Text = "Sign out";
            btnSignout.TextAlign = ContentAlignment.MiddleRight;
            btnSignout.UseVisualStyleBackColor = true;
            btnSignout.Click += btnSignout_Click_1;
            // 
            // btnAuthors
            // 
            btnAuthors.FlatAppearance.BorderSize = 0;
            btnAuthors.FlatStyle = FlatStyle.Flat;
            btnAuthors.Font = new Font("Segoe UI", 10F);
            btnAuthors.ForeColor = Color.FromArgb(21, 29, 72);
            btnAuthors.Location = new Point(74, 315);
            btnAuthors.Margin = new Padding(4, 3, 4, 3);
            btnAuthors.Name = "btnAuthors";
            btnAuthors.Size = new Size(86, 35);
            btnAuthors.TabIndex = 1;
            btnAuthors.Text = "Authors";
            btnAuthors.UseVisualStyleBackColor = true;
            btnAuthors.Click += btnAuthors_Click_1;
            // 
            // btnStudents
            // 
            btnStudents.FlatAppearance.BorderSize = 0;
            btnStudents.FlatStyle = FlatStyle.Flat;
            btnStudents.Font = new Font("Segoe UI", 10F);
            btnStudents.ForeColor = Color.FromArgb(21, 29, 72);
            btnStudents.Location = new Point(74, 257);
            btnStudents.Margin = new Padding(4, 3, 4, 3);
            btnStudents.Name = "btnStudents";
            btnStudents.Size = new Size(86, 35);
            btnStudents.TabIndex = 1;
            btnStudents.Text = "Students";
            btnStudents.UseVisualStyleBackColor = true;
            btnStudents.Click += btnStudents_Click_1;
            // 
            // btnTeachers
            // 
            btnTeachers.FlatAppearance.BorderSize = 0;
            btnTeachers.FlatStyle = FlatStyle.Flat;
            btnTeachers.Font = new Font("Segoe UI", 10F);
            btnTeachers.ForeColor = Color.FromArgb(21, 29, 72);
            btnTeachers.Location = new Point(74, 200);
            btnTeachers.Margin = new Padding(4, 3, 4, 3);
            btnTeachers.Name = "btnTeachers";
            btnTeachers.Size = new Size(86, 35);
            btnTeachers.TabIndex = 1;
            btnTeachers.Text = "Teachers";
            btnTeachers.UseVisualStyleBackColor = true;
            btnTeachers.Click += btnTeachers_Click_1;
            // 
            // btnLibrary
            // 
            btnLibrary.FlatAppearance.BorderSize = 0;
            btnLibrary.FlatStyle = FlatStyle.Flat;
            btnLibrary.Font = new Font("Segoe UI", 10F);
            btnLibrary.ForeColor = Color.FromArgb(21, 29, 72);
            btnLibrary.Location = new Point(74, 142);
            btnLibrary.Margin = new Padding(4, 3, 4, 3);
            btnLibrary.Name = "btnLibrary";
            btnLibrary.Size = new Size(86, 35);
            btnLibrary.TabIndex = 1;
            btnLibrary.Text = "Library";
            btnLibrary.UseVisualStyleBackColor = true;
            btnLibrary.Click += btnLibrary_Click_1;
            // 
            // btnBooks
            // 
            btnBooks.FlatAppearance.BorderSize = 0;
            btnBooks.FlatStyle = FlatStyle.Flat;
            btnBooks.Font = new Font("Segoe UI", 10F);
            btnBooks.ForeColor = Color.FromArgb(21, 29, 72);
            btnBooks.Location = new Point(74, 84);
            btnBooks.Margin = new Padding(4, 3, 4, 3);
            btnBooks.Name = "btnBooks";
            btnBooks.Size = new Size(86, 35);
            btnBooks.TabIndex = 1;
            btnBooks.Text = "Books";
            btnBooks.UseVisualStyleBackColor = true;
            btnBooks.Click += btnBooks_Click_1;
            // 
            // pnlMainBoard
            // 
            pnlMainBoard.BackColor = Color.FromArgb(93, 95, 239);
            pnlMainBoard.Controls.Add(btnDashboard);
            pnlMainBoard.Controls.Add(pictureBox3);
            pnlMainBoard.Location = new Point(0, 1);
            pnlMainBoard.Margin = new Padding(4, 3, 4, 3);
            pnlMainBoard.Name = "pnlMainBoard";
            pnlMainBoard.Size = new Size(176, 53);
            pnlMainBoard.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(61, 13);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(99, 30);
            btnDashboard.TabIndex = 1;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += btnDashboard_Click;
            // 
            // pictureBox3
            // 
            pictureBox3.Image = (Image)resources.GetObject("pictureBox3.Image");
            pictureBox3.Location = new Point(19, 16);
            pictureBox3.Margin = new Padding(4, 3, 4, 3);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(26, 24);
            pictureBox3.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox3.TabIndex = 0;
            pictureBox3.TabStop = false;
            // 
            // lblAuthors
            // 
            lblAuthors.AutoSize = true;
            lblAuthors.Font = new Font("Microsoft Sans Serif", 17F, FontStyle.Bold);
            lblAuthors.ForeColor = Color.FromArgb(21, 29, 72);
            lblAuthors.Location = new Point(86, 33);
            lblAuthors.Margin = new Padding(4, 0, 4, 0);
            lblAuthors.Name = "lblAuthors";
            lblAuthors.Size = new Size(137, 29);
            lblAuthors.TabIndex = 0;
            lblAuthors.Text = "AUTHORS";
            // 
            // authorConfigurationBindingSource
            // 
            authorConfigurationBindingSource.DataSource = typeof(AuthorConfiguration);
            // 
            // AuthorsForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(93, 95, 239);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1396, 713);
            Controls.Add(panel4);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "AuthorsForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "AuthorsForm";
            Load += AuthorsForm_Load;
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource1).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorBindingSource).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel9.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pbSignOut).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbAuthors).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbStudents).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbTeachers).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbLibrary).EndInit();
            ((System.ComponentModel.ISupportInitialize)pbBooks).EndInit();
            pnlMainBoard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)authorConfigurationBindingSource).EndInit();
            ((System.ComponentModel.ISupportInitialize)initialCreateBindingSource).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lblAuthorsTable;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label lblUser;
        private System.Windows.Forms.Label lblAuthorsUser;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.Label lbl;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblAuthors;
        private DataGridView dataGridViewAuthors;
        private BindingSource authorBindingSource;
        private BindingSource authorConfigurationBindingSource;
        private BindingSource initialCreateBindingSource;
        private Panel panel9;
        private PictureBox pbSignOut;
        private PictureBox pbAuthors;
        private PictureBox pbStudents;
        private PictureBox pbTeachers;
        private PictureBox pbLibrary;
        private PictureBox pbBooks;
        private Button btnSignout;
        private Button btnAuthors;
        private Button btnStudents;
        private Button btnTeachers;
        private Button btnLibrary;
        private Button btnBooks;
        private Panel pnlMainBoard;
        private PictureBox pictureBox3;
        private PictureBox pictureBox1;
        private Label lblAdmin;
        private Button btnDashboard;
        private BindingSource authorBindingSource1;
    }
}