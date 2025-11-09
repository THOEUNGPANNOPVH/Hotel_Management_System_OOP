using System;

namespace Hotel_Management_System.Models
{
    public class Booking
    {
        public int Booking_ID { get; set; }
        public int Customer_ID { get; set; }
        public int Room_ID { get; set; }
        public int Staff_ID { get; set; }
        public DateTime Check_In { get; set; }
        public DateTime Check_Out { get; set; }
        public int Num_Guests { get; set; }
        public decimal Paid_Amount { get; set; }
        public string Booking_Type { get; set; }
        public string Status { get; set; }
    }
}
