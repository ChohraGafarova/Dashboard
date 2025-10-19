using Microsoft.EntityFrameworkCore;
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
    public partial class BooksForm : Form
    {
        private readonly DashboardDbContext _context;
        public BooksForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void BooksForm_Load(object sender, EventArgs e)
        {
            LoadBooksDataGridView();
        }
        private void LoadBooksDataGridView()
        {
            var books = _context.Books
                .Select(b => new
                {
                    b.Id,
                    b.Name,
                    b.Pages,
                    b.IdThemes,
                    b.IdCategory,
                    b.IdAuthor,
                    b.IdPress,
                    b.Comment,
                    b.Quantity
                })
                .ToList();

            dataGridViewBooks.DataSource = books;
            ConfigureDataGridView();
        }

        private void ConfigureDataGridView()
        {
            dataGridViewBooks.Columns["Id"].HeaderText = "ID";
            dataGridViewBooks.Columns["Name"].HeaderText = "Name";
            dataGridViewBooks.Columns["Pages"].HeaderText = "Pages";
            dataGridViewBooks.Columns["IdThemes"].HeaderText = "Themes ID";
            dataGridViewBooks.Columns["IdCategory"].HeaderText = "Category ID";
            dataGridViewBooks.Columns["IdAuthor"].HeaderText = "Author ID";
            dataGridViewBooks.Columns["IdPress"].HeaderText = "Press ID";
            dataGridViewBooks.Columns["Comment"].HeaderText = "Comment";
            dataGridViewBooks.Columns["Quantity"].HeaderText = "Quantity";

            // Adjust column widths if necessary
            dataGridViewBooks.Columns["Id"].Width = 50;
            dataGridViewBooks.Columns["Name"].Width = 150;
            dataGridViewBooks.Columns["Pages"].Width = 50;
            dataGridViewBooks.Columns["IdThemes"].Width = 80;
            dataGridViewBooks.Columns["IdCategory"].Width = 80;
            dataGridViewBooks.Columns["IdAuthor"].Width = 80;
            dataGridViewBooks.Columns["IdPress"].Width = 80;
            dataGridViewBooks.Columns["Comment"].Width = 200;
            dataGridViewBooks.Columns["Quantity"].Width = 50;

            // Set read-only mode if needed
            dataGridViewBooks.ReadOnly = true;

            // Disable user sorting
            foreach (DataGridViewColumn column in dataGridViewBooks.Columns)
            {
                column.SortMode = DataGridViewColumnSortMode.NotSortable;
            }
        }
        private void label2_Click(object sender, EventArgs e)
        {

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
            this.Close();
            NavigationHelper.OpenDashboardForm();
        }
    }


}

