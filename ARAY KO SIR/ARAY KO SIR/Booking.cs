using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARAY_KO_SIR
{
    public partial class Booking : Form
    {
        public Booking()
        {
            InitializeComponent();
        }


        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            int selectedId;

            selectedId = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);

            txtGuestName.Text = dataGridView1.Rows[e.RowIndex].Cells["GuestName"].Value.ToString();
            txtRoomNo.Text = dataGridView1.Rows[e.RowIndex].Cells["Room_No"].Value.ToString();
            txtRoomType.Text = dataGridView1.Rows[e.RowIndex].Cells["Room_Type"].Value.ToString();
            txtHotelCode.Text = dataGridView1.Rows[e.RowIndex].Cells["Hotel_Code"].Value.ToString();
        }

        private void LoadBookings()
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM booking";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";


            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "INSERT INTO booking (GuestName, Room_No, Room_Type, Hotel_Code) " +
                               "VALUES (@GuestName, @Room_No, @Room_Type, @Hotel_Code)";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
                cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
                cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
                cmd.Parameters.AddWithValue("@Hotel_Code", txtHotelCode.Text);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Booking Saved Successfully!");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM booking";
                MySqlDataAdapter da = new MySqlDataAdapter(query, conn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dataGridView1.DataSource = dt;

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                int selectedId = Convert.ToInt32(dataGridView1.SelectedRows[0].Cells["id"].Value);

                string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
                MySqlConnection conn = new MySqlConnection(connStr);

                try
                {
                    conn.Open();

                    string query = "DELETE FROM booking WHERE id=@id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@id", selectedId);

                    cmd.ExecuteNonQuery();

                    conn.Close();

                    MessageBox.Show("Deleted successfully!");

                    LoadBookings();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Pumili ka muna ng row sa table!");
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtGuestName.Clear();
            txtRoomNo.Clear();
            txtRoomType.Clear();
            txtHotelCode.Clear();

            txtGuestName.Focus();


            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string query = "INSERT INTO booking (GuestName, Room_No, Room_Type, Hotel_Code) " +
                           "VALUES (@GuestName, @Room_No, @Room_Type, @Hotel_Code)";

            MySqlCommand cmd = new MySqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
            cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
            cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@Hotel_Code", txtHotelCode.Text);

            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Saved successfully!");

            LoadBookings(); // refresh grid
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "UPDATE booking SET GuestName=@GuestName, Room_No=@Room_No, Room_Type=@Room_Type, Hotel_Code=@Hotel_Code WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
                cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
                cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
                cmd.Parameters.AddWithValue("@Hotel_Code", txtHotelCode.Text);
                cmd.Parameters.AddWithValue("@id", int.Parse (txtId.Text));

                cmd.ExecuteNonQuery();

                conn.Close();

                MessageBox.Show("Updated successfully!");

                LoadBookings(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

    }
}

    




