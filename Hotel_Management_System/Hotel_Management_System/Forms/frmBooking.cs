using Hotel_Management_System.DAL;
using Hotel_Management_System.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Hotel_Management_System.Forms
{
    public partial class frmBooking : Form
    {
        private readonly BookingDAL bookingDAL;
        private readonly string connectionString = @"Data Source=.;Initial Catalog=HotelDB;Integrated Security=True"; // ✅ Change to your connection
        public frmBooking()
        {
            InitializeComponent();
            bookingDAL = new BookingDAL(connectionString);
            LoadData();
            LoadCustomers();
            LoadStaff();
            LoadRoomType();
            LoadBookingType();
            LoadStatus();
        }
        // ✅ Load all booking data
        private void LoadData()
        {
            dgvReservation.DataSource = bookingDAL.GetAllBookings();
        }

        // ✅ Load Customer ComboBox
        private void LoadCustomers()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Customer_ID, Full_Name FROM Customer", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboCustomers.DataSource = dt;
                cboCustomers.DisplayMember = "Full_Name";
                cboCustomers.ValueMember = "Customer_ID";
                cboCustomers.SelectedIndex = -1;
            }
        }

        // ✅ Load Staff ComboBox
        private void LoadStaff()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Staff_ID, Full_Name FROM Staff", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboStaff.DataSource = dt;
                cboStaff.DisplayMember = "Full_Name";
                cboStaff.ValueMember = "Staff_ID";
                cboStaff.SelectedIndex = -1;
            }
        }

        // ✅ Load Room ComboBox
        private void LoadRoomType()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter("SELECT Room_ID, Room_Type FROM Room", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cboRoomType.DataSource = dt;
                cboRoomType.DisplayMember = "Room_Type";
                cboRoomType.ValueMember = "Room_ID";
                cboRoomType.SelectedIndex = -1;
            }
        }

        // ✅ Load Booking Type ComboBox
        private void LoadBookingType()
        {
            cboBookingType.Items.AddRange(new[] { "Online", "Walk-in", "Phone" });
            cboBookingType.SelectedIndex = -1;
        }

        // ✅ Load Status ComboBox
        private void LoadStatus()
        {
            cboStatus.Items.AddRange(new[] { "Active", "Reserved", "Checked Out", "Pending" });
            cboStatus.SelectedIndex = -1;
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            Booking b = new Booking
            {
                Customer_ID = Convert.ToInt32(cboCustomers.SelectedValue),
                Room_ID = Convert.ToInt32(cboRoomType.SelectedValue),
                Staff_ID = Convert.ToInt32(cboStaff.SelectedValue),
                Check_In = dtpCheckIn.Value,
                Check_Out = dtpCheckOut.Value,
                Num_Guests = Convert.ToInt32(txtGuests.Text),
                Paid_Amount = Convert.ToDecimal(txtBookingAmount.Text),
                Booking_Type = cboBookingType.Text,
                Status = cboStatus.Text
            };

            bookingDAL.AddBooking(b);
            MessageBox.Show("Booking added successfully!");
            LoadData();
            ClearData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtReservationID.Text))
            {
                MessageBox.Show("⚠️ Select a booking to update!");
                return;
            }

            Booking b = new Booking
            {
                Booking_ID = Convert.ToInt32(txtReservationID.Text),
                Customer_ID = Convert.ToInt32(cboCustomers.SelectedValue),
                Room_ID = Convert.ToInt32(cboRoomType.SelectedValue),
                Staff_ID = Convert.ToInt32(cboStaff.SelectedValue),
                Check_In = dtpCheckIn.Value,
                Check_Out = dtpCheckOut.Value,
                Num_Guests = Convert.ToInt32(txtGuests.Text),
                Paid_Amount = Convert.ToDecimal(txtBookingAmount.Text),
                Booking_Type = cboBookingType.Text,
                Status = cboStatus.Text
            };

            bookingDAL.UpdateBooking(b);
            MessageBox.Show("Booking updated successfully!");
            LoadData();
            ClearData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtReservationID.Text))
            {
                MessageBox.Show("Select a booking to delete!");
                return;
            }

            int bookingId = Convert.ToInt32(txtReservationID.Text);
            bookingDAL.DeleteBooking(bookingId);
            MessageBox.Show("Booking deleted successfully!");
            LoadData();
            ClearData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
        private void ClearData()
        {
            txtReservationID.Clear();
            cboCustomers.SelectedIndex = -1;
            cboRoomType.SelectedIndex = -1;
            cboStaff.SelectedIndex = -1;
            cboBookingType.SelectedIndex = -1;
            cboStatus.SelectedIndex = -1;
            txtGuests.Clear();
            txtBookingAmount.Clear();
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;
        }

        private void dgvReservation_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvReservation.Rows[e.RowIndex];
                txtReservationID.Text = row.Cells["Booking_ID"].Value.ToString();
                cboCustomers.SelectedValue = row.Cells["Customer_ID"].Value;
                cboRoomType.SelectedValue = row.Cells["Room_ID"].Value;
                cboStaff.SelectedValue = row.Cells["Staff_ID"].Value;
                txtGuests.Text = row.Cells["Num_Guests"].Value.ToString();
                txtBookingAmount.Text = row.Cells["Paid_Amount"].Value.ToString();
                cboBookingType.Text = row.Cells["Booking_Type"].Value.ToString();
                cboStatus.Text = row.Cells["Status"].Value.ToString();
                dtpCheckIn.Value = Convert.ToDateTime(row.Cells["Check_In"].Value);
                dtpCheckOut.Value = Convert.ToDateTime(row.Cells["Check_Out"].Value);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = bookingDAL.GetAllBookings();
            string search = txtSearch.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = $"Convert(Booking_ID, 'System.String') LIKE '%{search}%' OR Status LIKE '%{search}%'";
            dgvReservation.DataSource = dt;
        }
    }
}
