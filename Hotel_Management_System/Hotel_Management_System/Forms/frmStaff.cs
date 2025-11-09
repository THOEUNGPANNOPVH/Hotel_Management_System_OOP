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
    public partial class frmStaff : Form
    {
        private readonly HotelCDB db = new HotelCDB();
        private StaffDAL staffDAL;
        public frmStaff()
        {
            InitializeComponent();
            db.Connection();
            staffDAL = new StaffDAL(db.con);
            LoadData();
        }
        private void LoadData()
        {
            dgvStaffs.DataSource = staffDAL.GetAllStaff();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Staff s = new Staff
            {
                Full_Name = txtFullname.Text,
                Gender = cboGender.Text,
                Position = txtPosition.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Salary = Convert.ToDecimal(txtSalary.Text)
            };

            staffDAL.AddStaff(s);
            MessageBox.Show("Staff added successfully!");
            LoadData();
            ClearData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Staff s = new Staff
            {
                Staff_ID = Convert.ToInt32(txtID.Text),
                Full_Name = txtFullname.Text,
                Gender = cboGender.Text,
                Position = txtPosition.Text,
                Phone = txtPhone.Text,
                Email = txtEmail.Text,
                Salary = Convert.ToDecimal(txtSalary.Text)
            };

            staffDAL.UpdateStaff(s);
            MessageBox.Show("Staff updated successfully!");
            LoadData();
            ClearData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this staff?",
                               "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int id = Convert.ToInt32(txtID.Text);
                staffDAL.DeleteStaff(id);
                MessageBox.Show("Staff deleted successfully!");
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
            txtID.Clear();
            txtFullname.Clear();
            cboGender.SelectedIndex = -1;
            txtPosition.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSalary.Clear();
            txtFullname.Focus();
        }


        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = staffDAL.GetAllStaff();
            string search = txtSearch.Text.Trim().Replace("'", "''");

            dt.DefaultView.RowFilter =
                $"Convert(Staff_ID, 'System.String') LIKE '%{search}%' OR Full_Name LIKE '%{search}%'";
            dgvStaffs.DataSource = dt;
        }
        

        private void dgvStaffs_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvStaffs.Rows[e.RowIndex];
                txtID.Text = row.Cells["Staff_ID"].Value.ToString();
                txtFullname.Text = row.Cells["Full_Name"].Value.ToString();
                cboGender.Text = row.Cells["Gender"].Value.ToString();
                txtPosition.Text = row.Cells["Position"].Value.ToString();
                txtPhone.Text = row.Cells["Phone"].Value.ToString();
                txtEmail.Text = row.Cells["Email"].Value.ToString();
                txtSalary.Text = row.Cells["Salary"].Value.ToString();
            }
        }
    }
    
}
