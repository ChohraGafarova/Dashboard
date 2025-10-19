using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DashboardFormTask.Migrations
{
    /// <inheritdoc />
    public partial class SeedData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // Seed data for Users
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Users (Name, Password, Role, CreatedDate, UpdatedDate) 
        //    VALUES 
        //        ('John Doe', 'password123', 'Teacher', GETDATE(), GETDATE()), 
        //        ('Jane Doe', 'password123', 'Student', GETDATE(), GETDATE()), 
        //        ('Alice Smith', 'password123', 'Student', GETDATE(), GETDATE()), 
        //        ('Bob Johnson', 'password123', 'Teacher', GETDATE(), GETDATE());
        //");

        //    migrationBuilder.Sql(@"
        //    INSERT INTO UserDetails (FirstName, LastName, Email, UserId, CreatedDate, UpdatedDate) 
        //    VALUES 
        //        ('John', 'Doe', 'johndoe@example.com', (SELECT Id FROM Users WHERE Name = 'John Doe'), GETDATE(), GETDATE()), 
        //        ('Jane', 'Doe', 'janedoe@example.com', (SELECT Id FROM Users WHERE Name = 'Jane Doe'), GETDATE(), GETDATE()), 
        //        ('Alice', 'Smith', 'alicesmith@example.com', (SELECT Id FROM Users WHERE Name = 'Alice Smith'), GETDATE(), GETDATE()), 
        //        ('Bob', 'Johnson', 'bobjohnson@example.com', (SELECT Id FROM Users WHERE Name = 'Bob Johnson'), GETDATE(), GETDATE());
        //");

        //    // Seed data for Authors
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Authors (FirstName, LastName) 
        //    VALUES 
        //        ('John', 'Doe'), 
        //        ('Jane', 'Austen'), 
        //        ('J.K.', 'Rowling'), 
        //        ('George', 'Orwell');
        //");

        //    // Seed data for Categories
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Categories (Name) 
        //    VALUES 
        //        ('Fiction'), 
        //        ('Non-Fiction'), 
        //        ('Romance'), 
        //        ('Mystery'), 
        //        ('Thriller'), 
        //        ('Science Fiction'), 
        //        ('Fantasy');
        //");

        //    // Seed data for Departments
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Departments (Name) 
        //    VALUES 
        //        ('Mathematics'), 
        //        ('English'), 
        //        ('Science'), 
        //        ('History'), 
        //        ('Computer Science'), 
        //        ('Physics'), 
        //        ('Biology');
        //");

        //    // Seed data for Faculties
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Faculties (Name) 
        //    VALUES 
        //        ('Faculty of Science'), 
        //        ('Faculty of Engineering'), 
        //        ('Faculty of Humanities'), 
        //        ('Faculty of Business'), 
        //        ('Faculty of Law'), 
        //        ('Faculty of Medicine');
        //");

        //    // Seed data for Presses
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Presses (Name) 
        //    VALUES 
        //        ('Penguin Books'), 
        //        ('HarperCollins'), 
        //        ('Scholastic Press'), 
        //        ('Houghton Mifflin Harcourt');
        //");

        //    // Seed data for Themes
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Themes (Name) 
        //    VALUES 
        //        ('Classic'), 
        //        ('Romantic'), 
        //        ('Fantasy'), 
        //        ('Dystopian');
        //");

        //    migrationBuilder.Sql(@"
        //    INSERT INTO Teachers (FirstName, LastName, IdDep) 
        //    VALUES 
        //        ('John', 'Doe', (SELECT Id FROM Departments WHERE Name = 'Mathematics')), 
        //        ('Jane', 'Smith', (SELECT Id FROM Departments WHERE Name = 'English')), 
        //        ('Bob', 'Johnson', (SELECT Id FROM Departments WHERE Name = 'Science')), 
        //        ('Alice', 'Williams', (SELECT Id FROM Departments WHERE Name = 'History')), 
        //        ('Mike', 'Brown', (SELECT Id FROM Departments WHERE Name = 'Computer Science'));
        //");
        //    // Seed data for Groups
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Groups (Name, IdFaculty) 
        //    VALUES 
        //        ('Mathematics', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Science')), 
        //        ('English', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Engineering')), 
        //        ('Science', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Science')), 
        //        ('History', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Law')), 
        //        ('Computer Science', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Engineering')), 
        //        ('Physics', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Medicine')), 
        //        ('Biology', (SELECT Id FROM Faculties WHERE Name = 'Faculty of Medicine'));
        //");
        //    // Seed data for Students
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Students (FirstName, LastName, IdGroup, Term) 
        //    VALUES 
        //        ('John', 'Doe', (SELECT Id FROM Groups WHERE Name = 'Mathematics'), 'Fall 2022'), 
        //        ('Jane', 'Smith', (SELECT Id FROM Groups WHERE Name = 'English'), 'Spring 2023'), 
        //        ('Bob', 'Johnson', (SELECT Id FROM Groups WHERE Name = 'Science'), 'Fall 2022'), 
        //        ('Alice', 'Williams', (SELECT Id FROM Groups WHERE Name = 'History'), 'Summer 2022'), 
        //        ('Mike', 'Brown', (SELECT Id FROM Groups WHERE Name = 'Computer Science'), 'Spring 2023');
        //");

        
        //    // Seed data for Libs
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Libs (FirstName, LastName) 
        //    VALUES 
        //        ('John', 'Doe'), 
        //        ('Jane', 'Smith'), 
        //        ('Bob', 'Johnson'), 
        //        ('Alice', 'Williams'), 
        //        ('Mike', 'Brown');
        //");

        //    // Seed data for SCards
        //    migrationBuilder.Sql(@"
        //    INSERT INTO SCards (IdStudent, IdBook, DateOut, DateIn, IdLib, TimeLimit) 
        //    VALUES 
        //        (4, (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-01-01', '2022-01-15', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-01-14T00:00:00'), 
        //        (4, (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-01-05', '2022-01-20', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-01-20T00:00:00'), 
        //        (5, (SELECT Id FROM Books WHERE Name = 'Harry Potter and the Philosopher''s Stone'), '2022-01-10', '2022-01-25', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-01-25T00:00:00'), 
        //        (6, (SELECT Id FROM Books WHERE Name = '1984'), '2022-01-12', '2022-02-01', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-02-01T00:00:00'), 
        //        (7, (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-01-15', '2022-02-05', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-02-05T00:00:00'), 
        //        (8, (SELECT Id FROM Books WHERE Name = 'Harry Potter and the Philosopher''s Stone'), '2022-01-18', '2022-02-10', (SELECT Id FROM Libs WHERE FirstName = 'John'), '2022-02-10T00:00:00');
        //");

        //    // Seed data for TCards
        //    migrationBuilder.Sql(@"
        //    INSERT INTO TCards (IdTeacher, IdBook, DateOut, DateIn, IdLib, TimeLimit) 
        //    VALUES 
        //        (1, 2, '2022-01-01', '2022-01-15', (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-01-15T00:00:00'), 
        //        (1, 2, '2022-01-05', '2022-01-20', (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-01-20T00:00:00'), 
        //        (2, 3, '2022-01-10', '2022-01-25', (SELECT Id FROM Books WHERE Name = 'Harry Potter and the Philosopher''s Stone'), '2022-01-25T00:00:00'), '2022-01-25T00:00:00'), 
        //        (3, 4, '2022-01-12', '2022-02-01', (SELECT Id FROM Books WHERE Name = '1984'), '2022-01-25T00:00:00'), '2022-02-01T00:00:00'), 
        //        (4, 4, '2022-01-15', '2022-02-05', (SELECT Id FROM Books WHERE Name = 'To Kill a Mockingbird'), '2022-02-05T00:00:00'), 
        //        (5, 5, '2022-01-18', '2022-02-10', (SELECT Id FROM Books WHERE Name = 'Harry Potter and the Philosopher''s Stone'), '2022-01-25T00:00:00'), '2022-02-10T00:00:00');
        //");

        //    // Seed data for Books
        //    migrationBuilder.Sql(@"
        //    INSERT INTO Books (Name, Pages, IdThemes, IdCategory, IdAuthor, IdPress, Comment, Quantity) 
        //    VALUES 
        //        ('To Kill a Mockingbird', 281, 1, 1, 1, 1, 'A classic novel', 10), 
        //        ('Pride and Prejudice', 320, 2, 2, 2, 2, 'A romantic novel', 15), 
        //        ('Harry Potter and the Philosopher''s Stone', 320, 3, 3, 3, 3, 'A fantasy novel', 20), 
        //        ('1984', 328, 4, 4, 4, 4, 'A dystopian novel', 12);
        //");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("DELETE FROM Users;");
            migrationBuilder.Sql("DELETE FROM UserDetails;");
            migrationBuilder.Sql("DELETE FROM Authors;");
            migrationBuilder.Sql("DELETE FROM Categories;");
            migrationBuilder.Sql("DELETE FROM Departments;");
            migrationBuilder.Sql("DELETE FROM Faculties;");
            migrationBuilder.Sql("DELETE FROM Presses;");
            migrationBuilder.Sql("DELETE FROM Themes;");
            migrationBuilder.Sql("DELETE FROM Teachers;");
            migrationBuilder.Sql("DELETE FROM Students;");
            migrationBuilder.Sql("DELETE FROM Groups;");
            migrationBuilder.Sql("DELETE FROM Libs;");
            migrationBuilder.Sql("DELETE FROM SCards;");
            migrationBuilder.Sql("DELETE FROM TCards;");
            migrationBuilder.Sql("DELETE FROM Books;");
        }
    }
}
