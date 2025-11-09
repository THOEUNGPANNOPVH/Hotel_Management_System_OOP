using System;
using System.Data;
using System.Data.SqlClient;
using Hotel_Management_System.Models;

namespace Hotel_Management_System.DAL
{
    public class BookingDAL
    {
        private readonly string _connectionString;

        public BookingDAL(string connectionString)
        {
            _connectionString = connectionString;
        }

        public DataTable GetAllBookings()
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_GetAllBookings", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                SqlDataAdapter adp = new SqlDataAdapter(com);
                DataTable dt = new DataTable();
                adp.Fill(dt);
                return dt;
            }
        }

        public void AddBooking(Booking b)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_AddBooking", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Customer_ID", b.Customer_ID);
                com.Parameters.AddWithValue("@Room_ID", b.Room_ID);
                com.Parameters.AddWithValue("@Staff_ID", b.Staff_ID);
                com.Parameters.AddWithValue("@Check_In", b.Check_In);
                com.Parameters.AddWithValue("@Check_Out", b.Check_Out);
                com.Parameters.AddWithValue("@Num_Guests", b.Num_Guests);
                com.Parameters.AddWithValue("@Paid_Amount", b.Paid_Amount);
                com.Parameters.AddWithValue("@Booking_Type", b.Booking_Type);
                com.Parameters.AddWithValue("@Status", b.Status);

                con.Open();
                com.ExecuteNonQuery();
            }
        }

        public void UpdateBooking(Booking b)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_UpdateBooking", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Booking_ID", b.Booking_ID);
                com.Parameters.AddWithValue("@Customer_ID", b.Customer_ID);
                com.Parameters.AddWithValue("@Room_ID", b.Room_ID);
                com.Parameters.AddWithValue("@Staff_ID", b.Staff_ID);
                com.Parameters.AddWithValue("@Check_In", b.Check_In);
                com.Parameters.AddWithValue("@Check_Out", b.Check_Out);
                com.Parameters.AddWithValue("@Num_Guests", b.Num_Guests);
                com.Parameters.AddWithValue("@Paid_Amount", b.Paid_Amount);
                com.Parameters.AddWithValue("@Booking_Type", b.Booking_Type);
                com.Parameters.AddWithValue("@Status", b.Status);

                con.Open();
                com.ExecuteNonQuery();
            }
        }

        public void DeleteBooking(int bookingId)
        {
            using (SqlConnection con = new SqlConnection(_connectionString))
            using (SqlCommand com = new SqlCommand("sp_DeleteBooking", con))
            {
                com.CommandType = CommandType.StoredProcedure;
                com.Parameters.AddWithValue("@Booking_ID", bookingId);

                con.Open();
                com.ExecuteNonQuery();
            }
        }
    }
}
