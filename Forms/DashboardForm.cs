using Dashboard.Entities;
using Dashboard.Forms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Dashboard
{
    public partial class DashboardForm : Form
    {
        private readonly DashboardDbContext _context;
        public DashboardForm()
        {
            InitializeComponent();
            _context = new DashboardDbContext();
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            LoadBooksByThemesChart();
            LoadBooksByCategoryChart();
            LoadOverdueChart();
            LoadTeachersVsStudentsChart();
        }
        private void LoadBooksByThemesChart()
        {
            var booksByThemes = _context.Books
                .GroupBy(b => b.IdThemes)
                .Select(group => new
                {
                    ThemeId = group.Key,
                    Count = group.Count(),
                    ThemeName = _context.Themes
                        .Where(t => t.Id == group.Key)
                        .Select(t => t.Name)
                        .FirstOrDefault()
                })
                .ToList();

            chPie.Series.Clear();
            chPie.Palette = ChartColorPalette.Pastel;

            var series = new Series
            {
                Name = "BooksByThemes",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Doughnut, 
                ["PieLabelStyle"] = "Outside",
                ["PieStartAngle"] = "270",
                ["DoughnutRadius"] = "50"
            };

            chPie.Series.Add(series);

            foreach (var item in booksByThemes)
            {
                series.Points.AddXY(item.ThemeName, item.Count);
            }
            chPie.Location = new System.Drawing.Point(-26, -33);
            chPie.Size = new System.Drawing.Size(450, 350);
            chPie.BackColor = System.Drawing.Color.Transparent;

            foreach (var chartArea in chPie.ChartAreas)
            {
                chartArea.BackColor = System.Drawing.Color.Transparent;
                chartArea.BorderColor = System.Drawing.Color.Transparent;
            }

            chPie.BorderlineDashStyle = ChartDashStyle.NotSet;

            chPie.Invalidate();
        }
        private void LoadBooksByCategoryChart()
        {
            var booksByCategory = _context.Books
        .GroupBy(b => b.IdCategory)
        .Select(group => new
        {
            CategoryId = group.Key,
            Count = group.Count(),
            CategoryName = _context.Categories
                .Where(c => c.Id == group.Key)
                .Select(c => c.Name)
                .FirstOrDefault()
        })
        .ToList();

            chBooksbyCategory.Series.Clear();
            chBooksbyCategory.Palette = ChartColorPalette.Bright;

            var series = new Series
            {
                Name = "BooksByCategory",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Column 
            };

            chBooksbyCategory.Series.Add(series);

            foreach (var item in booksByCategory)
            {
                series.Points.AddXY(item.CategoryName, item.Count);
            }


            chBooksbyCategory.Invalidate();
        }
        private void LoadOverdueChart()
        {
            var overdueBooks = _context.SCards
                .Where(s => s.DateIn < DateTime.Now)
                .GroupBy(s => s.IdBook)
                .Select(group => new
                {
                    BookId = group.Key,
                    OverdueCount = group.Count(),
                    BookTitle = _context.Books
                        .Where(b => b.Id == group.Key)
                        .Select(b => b.Name)
                        .FirstOrDefault()
                })
                .ToList();

            chOverdue.Series.Clear();
            chOverdue.Palette = ChartColorPalette.Bright;

            var series = new Series
            {
                Name = "OverdueBooks",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.StackedColumn
            };

            chOverdue.Series.Add(series);

            foreach (var item in overdueBooks)
            {
                series.Points.AddXY(item.BookTitle, item.OverdueCount);
            }

            chOverdue.Invalidate();
        }
        private void LoadTeachersVsStudentsChart()
        {
            var teacherCount = _context.Teachers.Count();
            var studentCount = _context.Students.Count();

            chTeachersVsStudents.Series.Clear();
            chTeachersVsStudents.Palette = ChartColorPalette.Bright;

            var teacherSeries = new Series
            {
                Name = "Teachers",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.Yellow 
            };

            teacherSeries.Points.AddXY("",teacherCount);

            var studentSeries = new Series
            {
                Name = "Students",
                IsVisibleInLegend = true,
                ChartType = SeriesChartType.Column,
                Color = System.Drawing.Color.LightGreen 
            };

            studentSeries.Points.AddXY("", studentCount);

            chTeachersVsStudents.Series.Add(teacherSeries);
            chTeachersVsStudents.Series.Add(studentSeries);

            var chartArea = chTeachersVsStudents.ChartAreas[0];
            chartArea.AxisX.Title = "Teachers  Students";
            chartArea.AxisX.LabelStyle.Angle = 0;

            foreach (var series in chTeachersVsStudents.Series)
            {
                series["PointWidth"] = "3";
            }

            chTeachersVsStudents.ChartAreas[0].AxisX.LabelStyle.Angle = -90;
            chTeachersVsStudents.ChartAreas[0].AxisY.Title = "Count";

            chTeachersVsStudents.ChartAreas[0].BackColor = System.Drawing.Color.Transparent;
            chTeachersVsStudents.BackColor = System.Drawing.Color.Transparent; 

            chTeachersVsStudents.Titles.Clear();

            chTeachersVsStudents.Invalidate();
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
        private void btnSignOut_Click(object sender, EventArgs e)
        {
            NavigationHelper.SignOut(this);
        }

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            NavigationHelper.OpenDashboardForm();
        }

        

    }



}

