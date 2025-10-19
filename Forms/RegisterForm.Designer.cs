namespace Dashboard.Forms
{
    partial class RegisterForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(RegisterForm));
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            txtConfirmPassword = new TextBox();
            btnRegister = new Button();
            lblRegister = new Label();
            lblUsername = new Label();
            lblPassword = new Label();
            lblConfirmPassword = new Label();
            rbtnTeacher = new RadioButton();
            rbtnStudent = new RadioButton();
            lblRole = new Label();
            btnBackToLogin = new Button();
            SuspendLayout();
            // 
            // txtUsername
            // 
            txtUsername.Location = new Point(250, 160);
            txtUsername.Margin = new Padding(4, 3, 4, 3);
            txtUsername.Name = "txtUsername";
            txtUsername.Size = new Size(159, 23);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(250, 253);
            txtPassword.Margin = new Padding(4, 3, 4, 3);
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '*';
            txtPassword.Size = new Size(159, 23);
            txtPassword.TabIndex = 1;
            // 
            // txtConfirmPassword
            // 
            txtConfirmPassword.Location = new Point(250, 306);
            txtConfirmPassword.Margin = new Padding(4, 3, 4, 3);
            txtConfirmPassword.Name = "txtConfirmPassword";
            txtConfirmPassword.PasswordChar = '*';
            txtConfirmPassword.Size = new Size(159, 23);
            txtConfirmPassword.TabIndex = 2;
            // 
            // btnRegister
            // 
            btnRegister.BackColor = Color.Transparent;
            btnRegister.FlatAppearance.BorderSize = 0;
            btnRegister.Font = new Font("Sylfaen", 12.75F);
            btnRegister.Location = new Point(120, 399);
            btnRegister.Margin = new Padding(4, 3, 4, 3);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(205, 36);
            btnRegister.TabIndex = 3;
            btnRegister.Text = "Register";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // lblRegister
            // 
            lblRegister.AutoSize = true;
            lblRegister.BackColor = Color.Transparent;
            lblRegister.Font = new Font("Snap ITC", 26.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblRegister.ForeColor = Color.White;
            lblRegister.Location = new Point(130, 75);
            lblRegister.Margin = new Padding(4, 0, 4, 0);
            lblRegister.Name = "lblRegister";
            lblRegister.Size = new Size(195, 45);
            lblRegister.TabIndex = 4;
            lblRegister.Text = "Register";
            // 
            // lblUsername
            // 
            lblUsername.AutoSize = true;
            lblUsername.BackColor = Color.Transparent;
            lblUsername.Font = new Font("MV Boli", 15F, FontStyle.Bold);
            lblUsername.ForeColor = Color.White;
            lblUsername.Location = new Point(42, 154);
            lblUsername.Margin = new Padding(4, 0, 4, 0);
            lblUsername.Name = "lblUsername";
            lblUsername.Size = new Size(117, 26);
            lblUsername.TabIndex = 5;
            lblUsername.Text = "Username:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = Color.Transparent;
            lblPassword.Font = new Font("MV Boli", 15F, FontStyle.Bold);
            lblPassword.ForeColor = Color.White;
            lblPassword.Location = new Point(42, 249);
            lblPassword.Margin = new Padding(4, 0, 4, 0);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(113, 26);
            lblPassword.TabIndex = 5;
            lblPassword.Text = "Password:";
            // 
            // lblConfirmPassword
            // 
            lblConfirmPassword.AutoSize = true;
            lblConfirmPassword.BackColor = Color.Transparent;
            lblConfirmPassword.Font = new Font("MV Boli", 15F, FontStyle.Bold);
            lblConfirmPassword.ForeColor = Color.White;
            lblConfirmPassword.Location = new Point(42, 301);
            lblConfirmPassword.Margin = new Padding(4, 0, 4, 0);
            lblConfirmPassword.Name = "lblConfirmPassword";
            lblConfirmPassword.Size = new Size(204, 26);
            lblConfirmPassword.TabIndex = 5;
            lblConfirmPassword.Text = "Confirm Password:";
            // 
            // rbtnTeacher
            // 
            rbtnTeacher.AutoSize = true;
            rbtnTeacher.BackColor = Color.Transparent;
            rbtnTeacher.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            rbtnTeacher.ForeColor = Color.White;
            rbtnTeacher.Location = new Point(325, 206);
            rbtnTeacher.Margin = new Padding(4, 3, 4, 3);
            rbtnTeacher.Name = "rbtnTeacher";
            rbtnTeacher.Size = new Size(71, 19);
            rbtnTeacher.TabIndex = 17;
            rbtnTeacher.TabStop = true;
            rbtnTeacher.Text = "Teacher";
            rbtnTeacher.UseVisualStyleBackColor = false;
            rbtnTeacher.CheckedChanged += rbtnTeacher_CheckedChanged;
            // 
            // rbtnStudent
            // 
            rbtnStudent.AutoSize = true;
            rbtnStudent.BackColor = Color.Transparent;
            rbtnStudent.Font = new Font("Malgun Gothic", 9F, FontStyle.Bold);
            rbtnStudent.ForeColor = Color.White;
            rbtnStudent.Location = new Point(251, 206);
            rbtnStudent.Margin = new Padding(4, 3, 4, 3);
            rbtnStudent.Name = "rbtnStudent";
            rbtnStudent.Size = new Size(71, 19);
            rbtnStudent.TabIndex = 16;
            rbtnStudent.TabStop = true;
            rbtnStudent.Text = "Student";
            rbtnStudent.UseVisualStyleBackColor = false;
            rbtnStudent.CheckedChanged += this.rbtnStudent_CheckedChanged;
            // 
            // lblRole
            // 
            lblRole.AutoSize = true;
            lblRole.BackColor = Color.Transparent;
            lblRole.Font = new Font("MV Boli", 15F, FontStyle.Bold);
            lblRole.ForeColor = Color.White;
            lblRole.Location = new Point(42, 208);
            lblRole.Margin = new Padding(4, 0, 4, 0);
            lblRole.Name = "lblRole";
            lblRole.Size = new Size(64, 26);
            lblRole.TabIndex = 15;
            lblRole.Text = "Role:";
            // 
            // btnBackToLogin
            // 
            btnBackToLogin.BackColor = Color.Transparent;
            btnBackToLogin.FlatAppearance.BorderSize = 0;
            btnBackToLogin.FlatStyle = FlatStyle.Flat;
            btnBackToLogin.Font = new Font("Arial", 10F, FontStyle.Italic | FontStyle.Underline);
            btnBackToLogin.ForeColor = Color.White;
            btnBackToLogin.Location = new Point(148, 442);
            btnBackToLogin.Margin = new Padding(4, 3, 4, 3);
            btnBackToLogin.Name = "btnBackToLogin";
            btnBackToLogin.Size = new Size(140, 31);
            btnBackToLogin.TabIndex = 18;
            btnBackToLogin.Text = "Back to Login";
            btnBackToLogin.UseVisualStyleBackColor = false;
            btnBackToLogin.Click += btnBackToLogin_Click;
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(93, 95, 239);
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(461, 566);
            Controls.Add(btnBackToLogin);
            Controls.Add(rbtnTeacher);
            Controls.Add(rbtnStudent);
            Controls.Add(lblRole);
            Controls.Add(lblConfirmPassword);
            Controls.Add(lblPassword);
            Controls.Add(lblUsername);
            Controls.Add(lblRegister);
            Controls.Add(btnRegister);
            Controls.Add(txtConfirmPassword);
            Controls.Add(txtPassword);
            Controls.Add(txtUsername);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4, 3, 4, 3);
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            Load += RegisterForm_Load;
            Click += RegisterForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.TextBox txtConfirmPassword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.Label lblRegister;
        private System.Windows.Forms.Label lblUsername;
        private System.Windows.Forms.Label lblPassword;
        private System.Windows.Forms.Label lblConfirmPassword;
        private System.Windows.Forms.RadioButton rbtnTeacher;
        private System.Windows.Forms.RadioButton rbtnStudent;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Button btnBackToLogin;
    }
}