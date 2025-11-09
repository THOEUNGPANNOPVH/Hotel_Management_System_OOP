using System.Data;
using System.Data.SqlClient;
using Hotel_Management_System.Models;

namespace Hotel_Management_System.DAL
{
    public class CustomerDAL
    {
        private readonly SqlConnection con;

        public CustomerDAL(SqlConnection connection)
        {
            con = connection;
        }

        public DataTable GetAllCustomers()
        {
            SqlCommand com = new SqlCommand("sp_GetAllCustomers", con);
            com.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adp = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            adp.Fill(dt);
            return dt;
        }

        public void AddCustomer(Customer c)
        {
            SqlCommand com = new SqlCommand("sp_AddCustomer", con);
            com.CommandType = CommandType.StoredProcedure;

            com.Parameters.AddWithValue("@Full_Name", c.Full_Name);
            com.Parameters.AddWithValue("@Gender", c.Gender);
            com.Parameters.AddWithValue("@Phone", c.Phone);
            com.Parameters.AddWithValue("@Address", c.Address);
            com.Parameters.AddWithValue("@National_ID", c.National_ID);

            com.ExecuteNonQuery();
        }

        public void UpdateCustomer(Customer c)
        {
            SqlCommand com = new SqlCommand("sp_UpdateCustomer", con);
            com.CommandType = CommandType.StoredProcedure;

            com.Parameters.AddWithValue("@Customer_ID", c.Customer_ID);
            com.Parameters.AddWithValue("@Full_Name", c.Full_Name);
            com.Parameters.AddWithValue("@Gender", c.Gender);
            com.Parameters.AddWithValue("@Phone", c.Phone);
            com.Parameters.AddWithValue("@Address", c.Address);
            com.Parameters.AddWithValue("@National_ID", c.National_ID);

            com.ExecuteNonQuery();
        }

        public void DeleteCustomer(int customerId)
        {
            SqlCommand com = new SqlCommand("sp_DeleteCustomer", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Customer_ID", customerId);
            com.ExecuteNonQuery();
        }
    }
}
