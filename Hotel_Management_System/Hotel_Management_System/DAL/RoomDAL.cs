using System.Data;
using System.Data.SqlClient;
using Hotel_Management_System.Models;

namespace Hotel_Management_System.DAL
{
    public class RoomDAL
    {
        private readonly SqlConnection con;

        public RoomDAL(SqlConnection connection)
        {
            con = connection;
        }

        public DataTable GetAllRooms()
        {
            SqlCommand com = new SqlCommand("sp_GetAllRooms", con);
            com.CommandType = CommandType.StoredProcedure;

            SqlDataAdapter adp = new SqlDataAdapter(com);
            DataTable dt = new DataTable();
            adp.Fill(dt);

            return dt;
        }

        public void AddRoom(Room room)
        {
            SqlCommand com = new SqlCommand("sp_AddRoom", con);
            com.CommandType = CommandType.StoredProcedure;

            com.Parameters.AddWithValue("@Room_Type", room.Room_Type);
            com.Parameters.AddWithValue("@Floor", room.Floor);
            com.Parameters.AddWithValue("@Price", room.Price);
            com.Parameters.AddWithValue("@Status", room.Status);

            com.ExecuteNonQuery();
        }

        public void UpdateRoom(Room room)
        {
            SqlCommand com = new SqlCommand("sp_UpdateRoom", con);
            com.CommandType = CommandType.StoredProcedure;

            com.Parameters.AddWithValue("@Room_ID", room.Room_ID);
            com.Parameters.AddWithValue("@Room_Type", room.Room_Type);
            com.Parameters.AddWithValue("@Floor", room.Floor);
            com.Parameters.AddWithValue("@Price", room.Price);
            com.Parameters.AddWithValue("@Status", room.Status);

            com.ExecuteNonQuery();
        }

        public void DeleteRoom(int roomId)
        {
            SqlCommand com = new SqlCommand("sp_DeleteRoom", con);
            com.CommandType = CommandType.StoredProcedure;
            com.Parameters.AddWithValue("@Room_ID", roomId);
            com.ExecuteNonQuery();
        }
    }
}
