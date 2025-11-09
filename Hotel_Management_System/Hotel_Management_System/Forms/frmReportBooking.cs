using Hotel_Management_System.DAL;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.Forms
{
    public partial class frmReportBooking : Form
    {
        private readonly BookingDAL bookingDAL;
        private readonly string connectionString = @"Data Source=.;Initial Catalog=HotelDB;Integrated Security=True";

        public frmReportBooking()
        {
            InitializeComponent();
            bookingDAL = new BookingDAL(connectionString);
            LoadData();
        }
        private void LoadData()
        {
            DataTable dt = bookingDAL.GetAllBookings();
            dgvReportBooking.DataSource = dt;
        }

        private void dgvReportBooking_CellClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
