using System.Data;
using System.Data.SqlClient;

namespace Hotel_Management_System.DAL
{
    public class ReportBookingDAL
    {
        private readonly string _connectionString;

        public ReportBookingDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable GetAllBookings()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllBookings", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
