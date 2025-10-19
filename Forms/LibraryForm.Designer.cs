namespace DashboardForm.Forms
{
    partial class LibraryForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(LibraryForm));
            panel2 = new Panel();
            pnlUser = new Panel();
            lblAdmin = new Label();
            lblUserDetail = new Label();
            lblUser = new Label();
            pictureBox2 = new PictureBox();
            lblDashboard = new Label();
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
            panel14 = new Panel();
            btnDashboard = new Button();
            pictureBox3 = new PictureBox();
            lblDashboardTheme = new Label();
            panel4 = new Panel();
            dataGridViewLibs = new DataGridView();
            label3 = new Label();
            panel2.SuspendLayout();
            pnlUser.SuspendLayout();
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
            panel14.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLibs).BeginInit();
            SuspendLayout();
            // 
            // panel2
            // 
            panel2.BackColor = Color.White;
            panel2.Controls.Add(pnlUser);
            panel2.Controls.Add(lblDashboard);
            panel2.Location = new Point(261, 0);
            panel2.Margin = new Padding(4, 3, 4, 3);
            panel2.Name = "panel2";
            panel2.Size = new Size(1136, 120);
            panel2.TabIndex = 20;
            // 
            // pnlUser
            // 
            pnlUser.Controls.Add(lblAdmin);
            pnlUser.Controls.Add(lblUserDetail);
            pnlUser.Controls.Add(lblUser);
            pnlUser.Controls.Add(pictureBox2);
            pnlUser.Location = new Point(894, 14);
            pnlUser.Margin = new Padding(4, 3, 4, 3);
            pnlUser.Name = "pnlUser";
            pnlUser.Size = new Size(215, 88);
            pnlUser.TabIndex = 2;
            pnlUser.Paint += pnlUser_Paint;
            // 
            // lblAdmin
            // 
            lblAdmin.AutoSize = true;
            lblAdmin.Location = new Point(100, 49);
            lblAdmin.Margin = new Padding(4, 0, 4, 0);
            lblAdmin.Name = "lblAdmin";
            lblAdmin.Size = new Size(43, 15);
            lblAdmin.TabIndex = 22;
            lblAdmin.Text = "Admin";
            // 
            // lblUserDetail
            // 
            lblUserDetail.AutoSize = true;
            lblUserDetail.Location = new Point(100, 50);
            lblUserDetail.Margin = new Padding(4, 0, 4, 0);
            lblUserDetail.Name = "lblUserDetail";
            lblUserDetail.Size = new Size(0, 15);
            lblUserDetail.TabIndex = 3;
            // 
            // lblUser
            // 
            lblUser.AutoSize = true;
            lblUser.Font = new Font("Microsoft Sans Serif", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblUser.Location = new Point(100, 20);
            lblUser.Margin = new Padding(4, 0, 4, 0);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(40, 16);
            lblUser.TabIndex = 2;
            lblUser.Text = "User";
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
            // lblDashboard
            // 
            lblDashboard.AutoSize = true;
            lblDashboard.Font = new Font("Microsoft Sans Serif", 27F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboard.ForeColor = Color.FromArgb(21, 29, 72);
            lblDashboard.Location = new Point(79, 33);
            lblDashboard.Margin = new Padding(4, 0, 4, 0);
            lblDashboard.Name = "lblDashboard";
            lblDashboard.Size = new Size(202, 40);
            lblDashboard.TabIndex = 0;
            lblDashboard.Text = "Dashboard";
            // 
            // panel1
            // 
            panel1.BackColor = Color.White;
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(panel9);
            panel1.Controls.Add(lblDashboardTheme);
            panel1.Location = new Point(-1, 0);
            panel1.Margin = new Padding(4, 3, 4, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(262, 715);
            panel1.TabIndex = 19;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(41, 15);
            pictureBox1.Margin = new Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(64, 63);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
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
            panel9.Controls.Add(panel14);
            panel9.Location = new Point(41, 117);
            panel9.Margin = new Padding(4, 3, 4, 3);
            panel9.Name = "panel9";
            panel9.Size = new Size(177, 502);
            panel9.TabIndex = 10;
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
            btnSignout.Click += btnSignout_Click;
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
            btnAuthors.Click += btnAuthors_Click;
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
            btnStudents.Click += btnStudents_Click;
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
            btnTeachers.Click += btnTeachers_Click;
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
            btnLibrary.Click += btnLibrary_Click;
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
            btnBooks.Click += btnBooks_Click;
            // 
            // panel14
            // 
            panel14.BackColor = Color.FromArgb(93, 95, 239);
            panel14.Controls.Add(btnDashboard);
            panel14.Controls.Add(pictureBox3);
            panel14.Location = new Point(0, 1);
            panel14.Margin = new Padding(4, 3, 4, 3);
            panel14.Name = "panel14";
            panel14.Size = new Size(176, 53);
            panel14.TabIndex = 0;
            // 
            // btnDashboard
            // 
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Tahoma", 11F, FontStyle.Bold);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(60, 11);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(99, 30);
            btnDashboard.TabIndex = 22;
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
            // lblDashboardTheme
            // 
            lblDashboardTheme.AutoSize = true;
            lblDashboardTheme.Font = new Font("Microsoft Sans Serif", 18.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDashboardTheme.ForeColor = Color.FromArgb(21, 29, 72);
            lblDashboardTheme.Location = new Point(115, 33);
            lblDashboardTheme.Margin = new Padding(4, 0, 4, 0);
            lblDashboardTheme.Name = "lblDashboardTheme";
            lblDashboardTheme.Size = new Size(126, 29);
            lblDashboardTheme.TabIndex = 0;
            lblDashboardTheme.Text = "LIBRARY";
            // 
            // panel4
            // 
            panel4.BackColor = Color.White;
            panel4.Controls.Add(dataGridViewLibs);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(340, 164);
            panel4.Margin = new Padding(4, 3, 4, 3);
            panel4.Name = "panel4";
            panel4.Size = new Size(972, 504);
            panel4.TabIndex = 21;
            // 
            // dataGridViewLibs
            // 
            dataGridViewLibs.AllowUserToAddRows = false;
            dataGridViewLibs.AllowUserToDeleteRows = false;
            dataGridViewLibs.AllowUserToOrderColumns = true;
            dataGridViewLibs.BackgroundColor = Color.White;
            dataGridViewLibs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewLibs.Location = new Point(43, 108);
            dataGridViewLibs.Name = "dataGridViewLibs";
            dataGridViewLibs.Size = new Size(872, 330);
            dataGridViewLibs.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 25F, FontStyle.Bold);
            label3.Location = new Point(43, 31);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(229, 39);
            label3.TabIndex = 4;
            label3.Text = "Library Table";
            // 
            // LibraryForm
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
            Name = "LibraryForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "LibraryForm";
            Load += LibraryForm_Load;
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            pnlUser.ResumeLayout(false);
            pnlUser.PerformLayout();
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
            panel14.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewLibs).EndInit();
            ResumeLayout(false);
        }

        #endregion
        private Panel panel2;
        private Panel pnlUser;
        private Label lblUserDetail;
        private Label lblUser;
        private PictureBox pictureBox2;
        private Label lblDashboard;
        private Panel panel1;
        private PictureBox pictureBox1;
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
        private Panel panel14;
        private PictureBox pictureBox3;
        private Label lblDashboardTheme;
        private Panel panel4;
        private DataGridView dataGridViewLibs;
        private Label label3;
        private Label lblAdmin;
        private Button btnDashboard;
    }
}