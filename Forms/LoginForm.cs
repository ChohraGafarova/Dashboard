using System;
using System.Linq;
using System.Windows.Forms;

namespace Dashboard.Forms
{
    public partial class LoginForm : Form
    {
        private readonly DashboardDbContext _context;
        public LoginForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }
        private void LoginForm_Load(object sender, EventArgs e)
        {
            
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (ValidateLogin(username, password))
            {
                MessageBox.Show("Login successful!");
                DashboardForm mainForm = new DashboardForm();
                mainForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password. Please try again.");
            }
        }

        private bool ValidateLogin(string username, string password)
        {
            var user = _context.Users.Where(u => u.Name == username && u.Password == password ).FirstOrDefault();
            return user != null; 
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
