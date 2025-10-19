using Dashboard.Forms;
using DashboardForm.Forms;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Dashboard
{
    public static class NavigationHelper
    {
        private static string _lblCurrentUser;

        public static void OpenDashboardForm()
        {
            DashboardForm mainForm = new DashboardForm();
            mainForm.Show();
        }
        public static void OpenBooksForm()
        {
            BooksForm booksForm = new BooksForm();
            booksForm.Show();
        }

        public static void OpenLibraryForm()
        {
            LibraryForm libraryForm = new LibraryForm();
            libraryForm.Show();
        }

        public static void OpenTeachersForm()
        {
            TeachersForm teachersForm = new TeachersForm();
            teachersForm.Show();
        }

        public static void OpenStudentsForm()
        {
            StudentsForm studentsForm = new StudentsForm();
            studentsForm.Show();
        }

        public static void OpenAuthorsForm()
        {
            AuthorsForm authorsForm = new AuthorsForm();
            authorsForm.Show();
        }
        public static void SignOut(Form currentForm)
        {
            currentForm.Close();
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
        }
       
        

        


    }

}
