using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Student_Mark_Management
{
    internal class Program
    {
        class MarkResult
        {
            public int Sum { get; set; }
            public double Percentage { get; set; }
            public string Grade { get; set; }
        }

        class Total
        {
            public MarkResult Calculate(int m1, int m2, int m3, int m4)
            {
                int sum = m1 + m2 + m3 + m4;
                double percentage = ((double)sum / 400) * 100;
                string grade = GetGrade(percentage);
                return new MarkResult { Sum = sum, Percentage = percentage, Grade = grade };
            }

            public string GetGrade(double percentage)
            {
                if (percentage >= 90) return "Grade A";
                if (percentage >= 80) return "Grade B";
                if (percentage >= 70) return "Grade C";
                if (percentage >= 60) return "Poor";
                if (percentage > 40) return "Passed";
                return "Failed";
            }
        }

        class StudentDatabaseManager
        {
            private string connectionString = @"Server=DESKTOP-D3Q6U07\SQLEXPRESS;Database=StudentMarkDB;Integrated Security=True;";

            public void InitializeDatabase()
            {
                string masterConnection = @"Server=DESKTOP-D3Q6U07\SQLEXPRESS;Database=master;Integrated Security=True;";
                using (SqlConnection conn = new SqlConnection(masterConnection))
                {
                    conn.Open();
                    string createDbQuery = @"IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'StudentMarkDB')
                                             BEGIN
                                                 CREATE DATABASE StudentMarkDB;
                                             END";
                    using (SqlCommand cmd = new SqlCommand(createDbQuery, conn))
                        cmd.ExecuteNonQuery();
                }

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string createTableQuery = @"IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Students')
                                                BEGIN
                                                    CREATE TABLE Students (
                                                        Id INT IDENTITY(1,1) PRIMARY KEY,
                                                        Name NVARCHAR(100),
                                                        RollNo INT UNIQUE,
                                                        Maths INT,
                                                        English INT,
                                                        Science INT,
                                                        Marathi INT,
                                                        TotalMarks INT,
                                                        Percentage FLOAT,
                                                        Grade NVARCHAR(50)
                                                    );
                                                END";
                    using (SqlCommand cmd = new SqlCommand(createTableQuery, conn))
                        cmd.ExecuteNonQuery();
                }
            }

            public void InsertStudent(string name, int rollNo, int maths, int english, int science, int marathi, int sum, double percentage, string grade)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "INSERT INTO Students (Name, RollNo, Maths, English, Science, Marathi, TotalMarks, Percentage, Grade) VALUES (@Name, @RollNo, @Maths, @English, @Science, @Marathi, @Total, @Percentage, @Grade)";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@Name", name);
                            cmd.Parameters.AddWithValue("@RollNo", rollNo);
                            cmd.Parameters.AddWithValue("@Maths", maths);
                            cmd.Parameters.AddWithValue("@English", english);
                            cmd.Parameters.AddWithValue("@Science", science);
                            cmd.Parameters.AddWithValue("@Marathi", marathi);
                            cmd.Parameters.AddWithValue("@Total", sum);
                            cmd.Parameters.AddWithValue("@Percentage", percentage);
                            cmd.Parameters.AddWithValue("@Grade", grade);
                            conn.Open();
                            cmd.ExecuteNonQuery();
                            Console.WriteLine("Student inserted successfully.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error inserting student: " + ex.Message);
                }
            }

            public void DisplayStudents()
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "SELECT * FROM Students";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            conn.Open();
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                Console.WriteLine("\n--- Student Records ---");
                                Console.WriteLine(string.Format("{0,-7} | {1,-15} | {2,-6} | {3,-7} | {4,-7} | {5,-7} | {6,-6} | {7,-5} | {8,-10}", "RollNo", "Name", "Maths", "English", "Science", "Marathi", "Total", "%", "Grade"));
                                while (reader.Read())
                                {
                                    Console.WriteLine(string.Format("{0,-7} | {1,-15} | {2,-6} | {3,-7} | {4,-7} | {5,-7} | {6,-6} | {7,-5} | {8,-10}", 
                                        reader["RollNo"], 
                                        reader["Name"], 
                                        reader["Maths"], 
                                        reader["English"], 
                                        reader["Science"], 
                                        reader["Marathi"], 
                                        reader["TotalMarks"], 
                                        reader["Percentage"], 
                                        reader["Grade"]));
                                }
                                Console.WriteLine("-----------------------\n");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error displaying students: " + ex.Message);
                }
            }

            public void UpdateStudent(int rollNo, int maths, int english, int science, int marathi, int sum, double percentage, string grade)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "UPDATE Students SET Maths=@Maths, English=@English, Science=@Science, Marathi=@Marathi, TotalMarks=@Total, Percentage=@Percentage, Grade=@Grade WHERE RollNo=@RollNo";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@RollNo", rollNo);
                            cmd.Parameters.AddWithValue("@Maths", maths);
                            cmd.Parameters.AddWithValue("@English", english);
                            cmd.Parameters.AddWithValue("@Science", science);
                            cmd.Parameters.AddWithValue("@Marathi", marathi);
                            cmd.Parameters.AddWithValue("@Total", sum);
                            cmd.Parameters.AddWithValue("@Percentage", percentage);
                            cmd.Parameters.AddWithValue("@Grade", grade);
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                Console.WriteLine("Student updated successfully.");
                            else
                                Console.WriteLine("Student with given RollNo not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error updating student: " + ex.Message);
                }
            }

            public void DeleteStudent(int rollNo)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        string query = "DELETE FROM Students WHERE RollNo=@RollNo";
                        using (SqlCommand cmd = new SqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@RollNo", rollNo);
                            conn.Open();
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                                Console.WriteLine("Student deleted successfully.");
                            else
                                Console.WriteLine("Student with given RollNo not found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error deleting student: " + ex.Message);
                }
            }
        }

        static void Main(string[] args)
        {
            StudentDatabaseManager db = new StudentDatabaseManager();
            try
            {
                Console.WriteLine("Initializing database connection...");
                db.InitializeDatabase();
                Console.WriteLine("Database Initialized.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to initialize database: " + ex.Message);
                Console.WriteLine("Ensure SQL Server is running locally.");
            }

            Total t = new Total();

            while (true)
            {
                Console.WriteLine("\n--- Student Management Menu ---");
                Console.WriteLine("1. Add Student");
                Console.WriteLine("2. View All Students");
                Console.WriteLine("3. Update Student");
                Console.WriteLine("4. Delete Student");
                Console.WriteLine("5. Exit");
                Console.Write("Enter choice: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        Console.Write("Enter Student name :: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter student RollNo :: ");
                        int Rollno = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter students Marks");
                        Console.Write("Maths :: ");
                        int maths = Convert.ToInt32(Console.ReadLine());
                        Console.Write("English :: ");
                        int english = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Science :: ");
                        int science = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Marathi :: ");
                        int marathi = Convert.ToInt32(Console.ReadLine());

                        var result = t.Calculate(maths, english, science, marathi);
                        Console.WriteLine($"\nCalculated Total: {result.Sum}, Percentage: {result.Percentage}%, Grade: {result.Grade}");
                        
                        db.InsertStudent(name, Rollno, maths, english, science, marathi, result.Sum, result.Percentage, result.Grade);
                        break;

                    case "2":
                        db.DisplayStudents();
                        break;

                    case "3":
                        Console.Write("Enter RollNo of student to update :: ");
                        int updateRollNo = Convert.ToInt32(Console.ReadLine());

                        Console.WriteLine("Enter new marks");
                        Console.Write("Maths :: ");
                        int umaths = Convert.ToInt32(Console.ReadLine());
                        Console.Write("English :: ");
                        int uenglish = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Science :: ");
                        int uscience = Convert.ToInt32(Console.ReadLine());
                        Console.Write("Marathi :: ");
                        int umarathi = Convert.ToInt32(Console.ReadLine());

                        var uResult = t.Calculate(umaths, uenglish, uscience, umarathi);
                        Console.WriteLine($"\nCalculated Total: {uResult.Sum}, Percentage: {uResult.Percentage}%, Grade: {uResult.Grade}");
                        
                        db.UpdateStudent(updateRollNo, umaths, uenglish, uscience, umarathi, uResult.Sum, uResult.Percentage, uResult.Grade);
                        break;

                    case "4":
                        Console.Write("Enter RollNo of student to delete :: ");
                        int delRollNo = Convert.ToInt32(Console.ReadLine());
                        db.DeleteStudent(delRollNo);
                        break;

                    case "5":
                        return;

                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }
    }
}
