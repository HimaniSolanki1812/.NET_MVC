using MVC.Models;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace MVC.Data
{
    public class STUDENTDB
    {
        public void addstudent(Student s)
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\First.net\MVC\App_Data\Student.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("insert into Student values(@sname,@scity)");

            cmd.Parameters.AddWithValue("@sname", s.studentName);
            cmd.Parameters.AddWithValue("@scity", s.studentCity);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();


        }
        public void updatestudent(Student s) 
        {
            SqlConnection con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\First.net\MVC\App_Data\Student.mdf;Integrated Security=True");
            SqlCommand cmd = new SqlCommand("update into Student values(@studentID,@sname,@scity)");
            cmd.Parameters.AddWithValue("@studentID", s.studentID);
            cmd.Parameters.AddWithValue("@sname", s.studentName);
            cmd.Parameters.AddWithValue("@scity", s.studentCity);
            con.Open();
            cmd.ExecuteNonQuery();
            con.Close();


        }
        public void removestudent(Student s) { }

    }
}
