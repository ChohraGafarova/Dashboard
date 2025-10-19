using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System;
using System.Linq;
using System.Windows.Forms;
using Dashboard.Entities;
using Dashboard.Configurations;

namespace Dashboard.Forms
{
    public partial class AuthorsForm : Form
    {
        private readonly DashboardDbContext _context;

        public AuthorsForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void AuthorsForm_Load(object sender, EventArgs e)
        {
            LoadAuthorsDataGridView();
        }
        private void LoadAuthorsDataGridView()
        {
            var authors = _context.Authors
                .Select(a => new { a.Id, a.FirstName, a.LastName })
                .ToList();

            dataGridViewAuthors.DataSource = authors;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewAuthors.Columns["Id"].HeaderText = "ID";
            dataGridViewAuthors.Columns["FirstName"].HeaderText = "First Name";
            dataGridViewAuthors.Columns["LastName"].HeaderText = "Last Name";

            // Adjust column widths if necessary
            dataGridViewAuthors.Columns["Id"].Width = 50;
            dataGridViewAuthors.Columns["FirstName"].Width = 150;
            dataGridViewAuthors.Columns["LastName"].Width = 150;

            // Set read-only mode if needed
            dataGridViewAuthors.ReadOnly = true;

            // Disable user sorting
            foreach (DataGridViewColumn column in dataGridViewAuthors.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }

        private void btnSignout_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
       

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenDashboardForm();
        }

        private void btnBooks_Click_1(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenBooksForm();
        }

        private void btnLibrary_Click_1(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenLibraryForm();
        }

        private void btnTeachers_Click_1(object sender, EventArgs e)
        {

            this.Close();
            NavigationHelper.OpenTeachersForm();
        }

        private void btnStudents_Click_1(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenStudentsForm();
        }

        private void btnAuthors_Click_1(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenAuthorsForm();
        }

        private void btnSignout_Click_1(object sender, EventArgs e)
        {
            NavigationHelper.SignOut(this);
        }
    }
}
