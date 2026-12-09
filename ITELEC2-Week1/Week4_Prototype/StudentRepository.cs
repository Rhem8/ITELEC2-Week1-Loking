using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace Week4_Prototype
{
    public class Student
    {
        public int StudentId { get; set; }

        public string FullName { get; set; } = "";

        public string Course { get; set; } = "";

        public int YearLevel { get; set; }
    }

    public class StudentRepository
    {
        private readonly string connectionString =
            @"Data Source=(localdb)\MSSQLLocalDB;
              Initial Catalog=Week4_StudentDB;
              Integrated Security=True;
              TrustServerCertificate=True";

        public int Add(Student student)
        {
            string query = @"
                INSERT INTO Students
                (FullName, Course, YearLevel)
                VALUES
                (@FullName, @Course, @YearLevel);
            ";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName",
                        System.Data.SqlDbType.NVarChar,
                        100
                    ).Value = student.FullName;

                    command.Parameters.Add(
                        "@Course",
                        System.Data.SqlDbType.NVarChar,
                        20
                    ).Value = student.Course;

                    command.Parameters.Add(
                        "@YearLevel",
                        System.Data.SqlDbType.Int
                    ).Value = student.YearLevel;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        public List<Student> GetAll()
        {
            List<Student> students = new List<Student>();

            string query = @"
                SELECT StudentId, FullName, Course, YearLevel
                FROM Students;
            ";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    connection.Open();

                    using (SqlDataReader reader =
                        command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            Student student = new Student();

                            student.StudentId =
                                reader.GetInt32(0);

                            student.FullName =
                                reader.GetString(1);

                            student.Course =
                                reader.GetString(2);

                            student.YearLevel =
                                reader.GetInt32(3);

                            students.Add(student);
                        }
                    }
                }
            }

            return students;
        }

        public int Update(Student student)
        {
            string query = @"
                UPDATE Students
                SET
                    FullName = @FullName,
                    Course = @Course,
                    YearLevel = @YearLevel
                WHERE StudentId = @StudentId;
            ";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@FullName",
                        System.Data.SqlDbType.NVarChar,
                        100
                    ).Value = student.FullName;

                    command.Parameters.Add(
                        "@Course",
                        System.Data.SqlDbType.NVarChar,
                        20
                    ).Value = student.Course;

                    command.Parameters.Add(
                        "@YearLevel",
                        System.Data.SqlDbType.Int
                    ).Value = student.YearLevel;

                    command.Parameters.Add(
                        "@StudentId",
                        System.Data.SqlDbType.Int
                    ).Value = student.StudentId;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }

        public int Delete(int studentId)
        {
            string query = @"
                DELETE FROM Students
                WHERE StudentId = @StudentId;
            ";

            using (SqlConnection connection =
                new SqlConnection(connectionString))
            {
                using (SqlCommand command =
                    new SqlCommand(query, connection))
                {
                    command.Parameters.Add(
                        "@StudentId",
                        System.Data.SqlDbType.Int
                    ).Value = studentId;

                    connection.Open();

                    return command.ExecuteNonQuery();
                }
            }
        }
    }
}
