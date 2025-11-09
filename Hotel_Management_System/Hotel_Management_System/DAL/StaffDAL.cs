using System.Data;
using System.Data.SqlClient;
using Hotel_Management_System.Models;

namespace Hotel_Management_System.DAL
{
    public class StaffDAL
    {
        private readonly SqlConnection con;

        public StaffDAL(SqlConnection connection)
        {
            con = connection;
        }

        public DataTable GetAllStaff()
        {
            SqlCommand cmd = new SqlCommand("sp_GetAllStaff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        public void AddStaff(Staff s)
        {
            SqlCommand cmd = new SqlCommand("sp_AddStaff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Full_Name", s.Full_Name);
            cmd.Parameters.AddWithValue("@Gender", s.Gender);
            cmd.Parameters.AddWithValue("@Position", s.Position);
            cmd.Parameters.AddWithValue("@Phone", s.Phone);
            cmd.Parameters.AddWithValue("@Email", s.Email);
            cmd.Parameters.AddWithValue("@Salary", s.Salary);

            if (con.State != ConnectionState.Open)
                con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void UpdateStaff(Staff s)
        {
            SqlCommand cmd = new SqlCommand("sp_UpdateStaff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Staff_ID", s.Staff_ID);
            cmd.Parameters.AddWithValue("@Full_Name", s.Full_Name);
            cmd.Parameters.AddWithValue("@Gender", s.Gender);
            cmd.Parameters.AddWithValue("@Position", s.Position);
            cmd.Parameters.AddWithValue("@Phone", s.Phone);
            cmd.Parameters.AddWithValue("@Email", s.Email);
            cmd.Parameters.AddWithValue("@Salary", s.Salary);

            if (con.State != ConnectionState.Open)
                con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }

        public void DeleteStaff(int id)
        {
            SqlCommand cmd = new SqlCommand("sp_DeleteStaff", con);
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.AddWithValue("@Staff_ID", id);

            if (con.State != ConnectionState.Open)
                con.Open();
            cmd.ExecuteNonQuery();
            con.Close();
        }
    }
}
