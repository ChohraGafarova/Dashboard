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
    public partial class StudentsForm : Form
    {
        private readonly DashboardDbContext _context;
        public StudentsForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void StudentsForm_Load(object sender, EventArgs e)
        {
            LoadStudentsDataGridView();
        }
        private void LoadStudentsDataGridView()
        {
            var students = _context.Students
                .Select(s => new { s.Id, s.FirstName, s.LastName, s.IdGroup, s.Term })
                .ToList();

            dataGridViewStudents.DataSource = students;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewStudents.Columns["Id"].HeaderText = "ID";
            dataGridViewStudents.Columns["FirstName"].HeaderText = "First Name";
            dataGridViewStudents.Columns["LastName"].HeaderText = "Last Name";
            dataGridViewStudents.Columns["IdGroup"].HeaderText = "Group ID";
            dataGridViewStudents.Columns["Term"].HeaderText = "Term";

            // Adjust column widths if necessary
            dataGridViewStudents.Columns["Id"].Width = 50;
            dataGridViewStudents.Columns["FirstName"].Width = 150;
            dataGridViewStudents.Columns["LastName"].Width = 150;
            dataGridViewStudents.Columns["IdGroup"].Width = 100;
            dataGridViewStudents.Columns["Term"].Width = 100;

            // Set read-only mode if needed
            dataGridViewStudents.ReadOnly = true;

            // Disable user sorting
            foreach (DataGridViewColumn column in dataGridViewStudents.Columns)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel14_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenDashboardForm();
        }
    }
}
