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
    public partial class frmHome : Form
    {
        frmStaff staff = new frmStaff();
        frmRoom room = new frmRoom();
        frmCustomers customer = new frmCustomers();
        frmBooking Booking = new frmBooking();
        frmPayment payment = new frmPayment();
        public frmHome()
        {
            InitializeComponent();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            this.Hide();
            staff.ShowDialog();
            this.Show();
        }

        private void btnRoom_Click(object sender, EventArgs e)
        {
            this.Hide();
            room.ShowDialog();
            this.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            this.Hide();
            customer.ShowDialog();
            this.Show();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            this.Hide();
            Booking.ShowDialog();
            this.Show();
        }

        private void btnPayment_Click(object sender, EventArgs e)
        {
            this.Hide();
            payment.ShowDialog();
            this.Show();
        }
    }
}
