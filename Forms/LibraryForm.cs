using Dashboard;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DashboardForm.Forms
{
    public partial class LibraryForm : Form
    {
        private readonly DashboardDbContext _context;
        public LibraryForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void LibraryForm_Load(object sender, EventArgs e)
        {
            LoadLibsDataGridView();
        }
        private void LoadLibsDataGridView()
        {
            var libs = _context.Libs
                .Select(l => new { l.Id, l.FirstName, l.LastName })
                .ToList();

            dataGridViewLibs.DataSource = libs;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewLibs.Columns["Id"].HeaderText = "ID";
            dataGridViewLibs.Columns["FirstName"].HeaderText = "First Name";
            dataGridViewLibs.Columns["LastName"].HeaderText = "Last Name";

            // Adjust column widths if necessary
            dataGridViewLibs.Columns["Id"].Width = 50;
            dataGridViewLibs.Columns["FirstName"].Width = 150;
            dataGridViewLibs.Columns["LastName"].Width = 150;

            // Set read-only mode if needed
            dataGridViewLibs.ReadOnly = true;

            // Disable user sorting
            foreach (DataGridViewColumn column in dataGridViewLibs.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void pnlUser_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenDashboardForm();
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
    }
}
