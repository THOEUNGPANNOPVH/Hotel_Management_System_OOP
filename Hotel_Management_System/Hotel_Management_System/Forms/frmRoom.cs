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
    public partial class frmRoom : Form
    {
        private readonly HotelCDB db = new HotelCDB();
        private RoomDAL roomDAL;
        public frmRoom()
        {
            InitializeComponent();
            db.Connection();
            roomDAL = new RoomDAL(db.con);
            LoadData();

        }
        private void LoadData()
        {
            dgvRooms.DataSource = roomDAL.GetAllRooms();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            Room r = new Room
            {
                Room_Type = cboRoomType.Text,
                Floor = Convert.ToInt32(txtFloor.Text),
                Price = Convert.ToDecimal(txtPrice.Text),
                Status = cboStatus.Text
            };

            roomDAL.AddRoom(r);
            MessageBox.Show("Room added successfully!");
            LoadData();
            ClearData();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            Room r = new Room
            {
                Room_ID = Convert.ToInt32(txtRoomID.Text),
                Room_Type = cboRoomType.Text,
                Floor = Convert.ToInt32(txtFloor.Text),
                Price = Convert.ToDecimal(txtPrice.Text),
                Status = cboStatus.Text
            };

            roomDAL.UpdateRoom(r);
            MessageBox.Show("Room updated successfully!");
            LoadData();
            ClearData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this room?",
                                "Confirm", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                int roomId = Convert.ToInt32(txtRoomID.Text);
                roomDAL.DeleteRoom(roomId);
                MessageBox.Show("Room deleted successfully!");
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
            txtRoomID.Clear();
            cboRoomType.SelectedIndex = -1;
            txtFloor.Clear();
            txtPrice.Clear();
            cboStatus.SelectedIndex = -1;
            txtRoomID.Focus();
        }

        private void dgvRooms_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvRooms.Rows[e.RowIndex];
                txtRoomID.Text = row.Cells["Room_ID"].Value.ToString();
                cboRoomType.Text = row.Cells["Room_Type"].Value.ToString();
                txtFloor.Text = row.Cells["Floor"].Value.ToString();
                txtPrice.Text = row.Cells["Price"].Value.ToString();
                cboStatus.Text = row.Cells["Status"].Value.ToString();
            }
        }
        
        private void btnSearch_Click(object sender, EventArgs e)
        {
            DataTable dt = roomDAL.GetAllRooms();
            string search = txtSearch.Text.Trim().Replace("'", "''");

            dt.DefaultView.RowFilter =
                $"Convert(Room_ID, 'System.String') LIKE '%{search}%' OR Room_Type LIKE '%{search}%'";
            dgvRooms.DataSource = dt;
        }
    }
}
