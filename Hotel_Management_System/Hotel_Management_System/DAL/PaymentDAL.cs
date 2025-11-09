using System;
using System.Data;
using System.Data.SqlClient;
using Hotel_Management_System.Models;

namespace Hotel_Management_System.DAL
{
    public class PaymentDAL
    {
        private readonly string _connectionString;

        public PaymentDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable GetAllPayments()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllPayments", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }

        public void AddPayment(Payment p)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_AddPayment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Booking_ID", p.Booking_ID);
                cmd.Parameters.AddWithValue("@Payment_Date", p.Payment_Date);
                cmd.Parameters.AddWithValue("@Payment_Method", p.Payment_Method);
                cmd.Parameters.AddWithValue("@Paid_Amount", p.Paid_Amount);
                cmd.Parameters.AddWithValue("@Remain_Amount", p.Remain_Amount);
                cmd.Parameters.AddWithValue("@Total_Amount", p.Total_Amount);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdatePayment(Payment p)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdatePayment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Payment_ID", p.Payment_ID);
                cmd.Parameters.AddWithValue("@Booking_ID", p.Booking_ID);
                cmd.Parameters.AddWithValue("@Payment_Date", p.Payment_Date);
                cmd.Parameters.AddWithValue("@Payment_Method", p.Payment_Method);
                cmd.Parameters.AddWithValue("@Paid_Amount", p.Paid_Amount);
                cmd.Parameters.AddWithValue("@Remain_Amount", p.Remain_Amount);
                cmd.Parameters.AddWithValue("@Total_Amount", p.Total_Amount);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeletePayment(int paymentId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DeletePayment", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Payment_ID", paymentId);

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable GetAllBookings()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand("SELECT Booking_ID FROM Booking", con))
            {
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt;
            }
        }
    }
}
