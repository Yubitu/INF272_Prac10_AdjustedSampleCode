using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Configuration;
using System.Data.SqlClient;

namespace RandomCourseFBook.Models
{
    public class DefaultDataService
    {
        private String ConnectionString;
        public static List<MarkRange> markRanges = null;

        public DefaultDataService() {
            ConnectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;

            markRanges = new List<MarkRange>();
            markRanges.Add(new MarkRange { Symbol = "F", MinOfRange = 0, MaxOfRange = 59 });
            markRanges.Add(new MarkRange { Symbol = "D", MinOfRange = 60, MaxOfRange = 64 });
            markRanges.Add(new MarkRange { Symbol = "D+", MinOfRange = 65, MaxOfRange = 69 });
            markRanges.Add(new MarkRange { Symbol = "C", MinOfRange = 70, MaxOfRange = 74 });
            markRanges.Add(new MarkRange { Symbol = "C+", MinOfRange = 75, MaxOfRange = 79 });
            markRanges.Add(new MarkRange { Symbol = "B", MinOfRange = 80, MaxOfRange = 84 });
            markRanges.Add(new MarkRange { Symbol = "B+", MinOfRange = 85, MaxOfRange = 89 });
            markRanges.Add(new MarkRange { Symbol = "A", MinOfRange = 90, MaxOfRange = 94 });
            markRanges.Add(new MarkRange { Symbol = "A+", MinOfRange = 95, MaxOfRange = 100 });
        }

        public List<Student> getAllStudentsByMarkRange(int min, int max)
        {
            const string sql = @"
        SELECT ID, FirstName, LastName, Sex, Grade
        FROM dbo.Students
        WHERE Grade BETWEEN @min AND @max
        ORDER BY LastName, FirstName;";

            var students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive)
            using (var myConnection = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, myConnection))
            {
                cmd.Parameters.AddWithValue("@min", min);
                cmd.Parameters.AddWithValue("@max", max);

                myConnection.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        students.Add(new Student
                        {
                            ID = rdr.GetInt32(rdr.GetOrdinal("ID")),
                            FirstName = rdr["FirstName"].ToString(),
                            Surname = rdr["LastName"].ToString(),
                            Sex = rdr["Sex"].ToString(),
                            Grade = rdr.GetInt32(rdr.GetOrdinal("Grade"))
                        });
                    }
                }
            }

            return students;
        }


        public List<Student> getAllStudentsBySexAndMarkRange(string sex, int min, int max)
        {
            const string sql = @"
        SELECT ID, FirstName, LastName, Sex, Grade
        FROM dbo.Students
        WHERE Sex = @sex AND Grade BETWEEN @min AND @max
        ORDER BY LastName, FirstName;";

            var students = new List<Student>();
            //TODO: get all students whose grade falls between min and max (inclusive) and whose recorded sex matches the method's first argument
            using (var myConnection = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, myConnection))
            {
                cmd.Parameters.AddWithValue("@sex", sex);
                cmd.Parameters.AddWithValue("@min", min);
                cmd.Parameters.AddWithValue("@max", max);

                myConnection.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        students.Add(new Student
                        {
                            ID = rdr.GetInt32(rdr.GetOrdinal("ID")),
                            FirstName = rdr["FirstName"].ToString(),
                            Surname = rdr["LastName"].ToString(), // map DB column to model
                            Sex = rdr["Sex"].ToString(),
                            Grade = rdr.GetInt32(rdr.GetOrdinal("Grade"))
                        });
                    }
                }
            }

            return students;
        }

        public List<Image> getAllImages()
        {
            const string sql = @"SELECT StudentID, B64Image FROM dbo.Images;"; 
            var images = new List<Image>();
            //TODO: Retrieve all the information associated with the images
            using (var myConnection = new SqlConnection(ConnectionString))
            using (var cmd = new SqlCommand(sql, myConnection))
            {
                myConnection.Open();
                using (var rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read())
                    {
                        images.Add(new Image
                        {
                            StudentID = rdr.GetInt32(rdr.GetOrdinal("StudentID")),
                            ImageRaw = rdr["B64Image"].ToString() // map B64Image -> ImageRaw in model
                        });
                    }
                }
            }

            return images;
        }



    }
}