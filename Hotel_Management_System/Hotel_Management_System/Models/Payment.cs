using System;

namespace Hotel_Management_System.Models
{
    public class Payment
    {
        public int Payment_ID { get; set; }
        public int Booking_ID { get; set; }
        public DateTime Payment_Date { get; set; }
        public string Payment_Method { get; set; }
        public decimal Paid_Amount { get; set; }
        public decimal Remain_Amount { get; set; }
        public decimal Total_Amount { get; set; }
    }
}
