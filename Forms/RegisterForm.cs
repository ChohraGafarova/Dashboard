using Dashboard.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using System.Windows.Forms;

namespace Dashboard.Forms
{
    public partial class RegisterForm : Form
    {
        private readonly DashboardDbContext context;

        public RegisterForm()
        {
            InitializeComponent();
            context = new DashboardDbContext();
        }

        private void RegisterForm_Load(object sender, EventArgs e)
        {

        }

        private void btnRegister_Click(object sender, EventArgs eventArgs)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (UsernameExists(username))
            {
                MessageBox.Show("Username already exists. Please choose a different username.");
                return;
            }

            User newUser = new User
            {
                Name = username,
                Password = password,
                Role = (rbtnStudent.Checked) ? "Student" : "Teacher",
                CreatedDate = DateTime.Now,
                UpdatedDate = DateTime.Now
            };

            context.Users.Add(newUser);
            context.SaveChanges();

            MessageBox.Show("Registration successful!");
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private bool UsernameExists(string username)
        {
            return context.Users.Any(u => u.Name == username);
        }

        private bool PasswordExists(string password)
        {
            return context.Users.Any(u => u.Password == password);
        }

        private void btnBackToLogin_Click(object sender, EventArgs e)
        {
            this.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }

        private void rbtnTeacher_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnTeacher.Checked)
            {
                // Update other UI elements as needed
                this.Text = "Register New Teacher";
                
            }
        }

        private void rbtnStudent_CheckedChanged(object sender, EventArgs e)
        {
            if (rbtnStudent.Checked)
            {

                // Update other UI elements as needed
                this.Text = "Register New Student";
                
            }
        }

        private void ClearForm()
        {
            // Clear all input fields
            txtUsername.Text = "";
            txtPassword.Text = "";
        }
    }
}
