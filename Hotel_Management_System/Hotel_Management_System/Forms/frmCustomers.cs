using Hotel_Management;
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
    public partial class frmCustomers : Form
    {
        private readonly HotelCDB db = new HotelCDB();
        private RoomDAL roomDAL;

        public CustomerDAL customerDAL { get; private set; }

        public frmCustomers()
        {
            InitializeComponent();
            db.Connection();
            customerDAL = new CustomerDAL(db.con);
            LoadData();
        }
        private void LoadData()
        {
            dgvCustomers.DataSource = customerDAL.GetAllCustomers();
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            Customer c = new Customer
            {
                Full_Name = txtFullName.Text,
                Gender = cboGender.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                National_ID = CboNationalID.Text
            };

            customerDAL.AddCustomer(c);
            MessageBox.Show("Customer added successfully!");
            LoadData();
            ClearData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Customer c = new Customer
            {
                Customer_ID = Convert.ToInt32(txtCustomerID.Text),
                Full_Name = txtFullName.Text,
                Gender = cboGender.Text,
                Phone = txtPhone.Text,
                Address = txtAddress.Text,
                National_ID = CboNationalID.Text
            };

            customerDAL.UpdateCustomer(c);
            MessageBox.Show("Customer updated successfully!");
            LoadData();
            ClearData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this customer?",
                               "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(txtCustomerID.Text);
                customerDAL.DeleteCustomer(id);
                MessageBox.Show("Customer deleted successfully!");
                LoadData();
                ClearData();
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearData();
        }
        private void ClearData()
        {
            txtCustomerID.Clear();
            txtFullName.Clear();
            cboGender.SelectedIndex = -1;
            txtPhone.Clear();
            txtAddress.Clear();
            CboNationalID.SelectedIndex = -1;
            txtFullName.Focus();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            DataTable dt = customerDAL.GetAllCustomers();
            string search = txtSearch.Text.Trim().Replace("'", "''");
            dt.DefaultView.RowFilter =
                $"Convert(Customer_ID, 'System.String') LIKE '%{search}%' OR Full_Name LIKE '%{search}%'";
            dgvCustomers.DataSource = dt;
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerID.Text = row.Cells["Customer_ID"].Value.ToString();
                txtFullName.Text = row.Cells["Full_Name"].Value.ToString();
                cboGender.Text = row.Cells["Gender"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtAddress.Text = row.Cells["Address"].Value.ToString();
                CboNationalID.Text = row.Cells["National_ID"].Value.ToString();
            }
        }
    }
}
