using Hotel_Management_System.DAL;
using Hotel_Management_System.Models;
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
    public partial class frmPayment : Form
    {
        private readonly PaymentDAL paymentDAL;
        private readonly string connectionString = @"Data Source=.;Initial Catalog=HotelDB;Integrated Security=True";
        frmReportBooking reportBooking = new frmReportBooking();
        public frmPayment()
        {
            InitializeComponent();
            paymentDAL = new PaymentDAL(connectionString);

            LoadBooking();
            LoadData();
            LoadPaymentMethods();
        }
        private void LoadBooking()
        {
            cboBooking.DataSource = paymentDAL.GetAllBookings();
            cboBooking.DisplayMember = "Booking_ID";
            cboBooking.ValueMember = "Booking_ID";
            cboBooking.SelectedIndex = -1;
        }
        private void LoadPaymentMethods()
        {
            cboMethod.Items.AddRange(new[] { "Cash", "Credit Card", "Mobile Payment", "Bank Transfer" });
            cboMethod.SelectedIndex = -1;
        }


        private void LoadData()
        {
            dgvPayment.DataSource = paymentDAL.GetAllPayments();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Payment p = new Payment
            {
                Booking_ID = Convert.ToInt32(cboBooking.SelectedValue),
                Payment_Date = dtpPaymentDete.Value,
                Payment_Method = cboMethod.Text,
                Paid_Amount = Convert.ToDecimal(txtPaidAmount.Text),
                Remain_Amount = Convert.ToDecimal(txtRemainAmount.Text),
                Total_Amount = Convert.ToDecimal(txtTotalAmount.Text)
            };

            paymentDAL.AddPayment(p);
            MessageBox.Show("Payment Added Successfully!");
            LoadData();
            ClearData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPaymentID.Text))
            {
                MessageBox.Show("Select a payment to update!");
                return;
            }

            Payment p = new Payment
            {
                Payment_ID = Convert.ToInt32(txtPaymentID.Text),
                Booking_ID = Convert.ToInt32(cboBooking.SelectedValue),
                Payment_Date = dtpPaymentDete.Value,
                Payment_Method = cboMethod.Text,
                Paid_Amount = Convert.ToDecimal(txtPaidAmount.Text),
                Remain_Amount = Convert.ToDecimal(txtRemainAmount.Text),
                Total_Amount = Convert.ToDecimal(txtTotalAmount.Text)
            };

            paymentDAL.UpdatePayment(p);
            MessageBox.Show("Payment Updated Successfully!");
            LoadData();
            ClearData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtPaymentID.Text))
            {
                MessageBox.Show("Select a payment to delete!");
                return;
            }

            int paymentId = Convert.ToInt32(txtPaymentID.Text);
            paymentDAL.DeletePayment(paymentId);
            MessageBox.Show("Payment Deleted Successfully!");
            LoadData();
            ClearData();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
        private void ClearData()
        {
            txtPaymentID.Clear();
            cboBooking.SelectedIndex = -1;
            cboMethod.SelectedIndex = -1;
            txtPaidAmount.Clear();
            txtRemainAmount.Clear();
            txtTotalAmount.Clear();
            dtpPaymentDete.Value = DateTime.Now;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = paymentDAL.GetAllPayments();
            string search = txtSearch.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter = $"Convert(Payment_ID, 'System.String') LIKE '%{search}%' OR Payment_Method LIKE '%{search}%'";
            dgvPayment.DataSource = dt;
        }

        private void dgvPayment_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvPayment.Rows[e.RowIndex];
                txtPaymentID.Text = row.Cells["Payment_ID"].Value.ToString();
                cboBooking.Text = row.Cells["Booking_ID"].Value.ToString();
                cboMethod.Text = row.Cells["Payment_Method"].Value.ToString();
                txtPaidAmount.Text = row.Cells["Paid_Amount"].Value.ToString();
                txtRemainAmount.Text = row.Cells["Remain_Amount"].Value.ToString();
                txtTotalAmount.Text = row.Cells["Total_Amount"].Value.ToString();
                dtpPaymentDete.Value = Convert.ToDateTime(row.Cells["Payment_Date"].Value);
            }
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            this.Hide();
            reportBooking.ShowDialog();
            this.Show();
        }
    }
}
