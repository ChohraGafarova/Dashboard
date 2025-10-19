using Dashboard.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dashboard.Forms
{
    public partial class TeachersForm : Form
    {
        private readonly DashboardDbContext _context;
        public TeachersForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void TeachersForm_Load(object sender, EventArgs e)
        {
            LoadTeachersDataGridView();
        }
        private void LoadTeachersDataGridView()
        {
            var teachers = _context.Teachers
                .Select(t => new { t.Id, t.FirstName, t.LastName, t.IdDep })
                .ToList();

            dataGridViewTeachers.DataSource = teachers;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewTeachers.Columns["Id"].HeaderText = "ID";
            dataGridViewTeachers.Columns["FirstName"].HeaderText = "First Name";
            dataGridViewTeachers.Columns["LastName"].HeaderText = "Last Name";
            dataGridViewTeachers.Columns["IdDep"].HeaderText = "Department ID";

            // Adjust column widths if necessary
            dataGridViewTeachers.Columns["Id"].Width = 50;
            dataGridViewTeachers.Columns["FirstName"].Width = 150;
            dataGridViewTeachers.Columns["LastName"].Width = 150;
            dataGridViewTeachers.Columns["IdDep"].Width = 100;

            // Set read-only mode if needed
            dataGridViewTeachers.ReadOnly = true;

            // Disable user sorting
            foreach (DataGridViewColumn column in dataGridViewTeachers.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void btnBooks_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenBooksForm();
        }

        private void btnLibrary_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenLibraryForm();
        }

        private void btnTeachers_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenTeachersForm();
        }

        private void btnStudents_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenStudentsForm();
        }

        private void btnAuthors_Click(object sender, EventArgs e)
        {
            this.Close();
            NavigationHelper.OpenAuthorsForm();
        }

        private void btnSignout_Click(object sender, EventArgs e)
        {
            NavigationHelper.SignOut(this);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenDashboardForm();
        }
    }
}
