using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace ARAY_KO_SIR
{
    public partial class Bill : Form
    {
        public Bill()
        {
            InitializeComponent();
        }

        private void LoadBookings()
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM room";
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

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";

            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "INSERT INTO bill (Id, GuestName, RoomType, RoomPrice) " +
                               "VALUES (@Id, @GuestName, @RoomType, @RoomPrice)";

                MySqlCommand cmd = new MySqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
                cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
                cmd.Parameters.AddWithValue("@Id", txtId.Text);
                cmd.Parameters.AddWithValue("@RoomPrice", txtRoomPrice.Text);






                cmd.ExecuteNonQuery();

                MessageBox.Show("Booking Saved Successfully!");

                conn.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            txtGuestName.Clear();
            txtRoomType.Clear();
            txtRoomPrice.Clear();
            txtId.Clear();









            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string query = "INSERT INTO bill ( GuestName, RoomType, Id, RoomPrice) " +
                           "VALUES ( @GuestName, @RoomType, @Id, @RoomPrice)";

            MySqlCommand cmd = new MySqlCommand(query, conn);


            cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
            cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@RoomPrice", txtRoomPrice.Text);






            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Saved successfully!");
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "UPDATE bill SET  Name=@Name, Age=@Age, WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@GuestName", txtGuestName.Text);
                cmd.Parameters.AddWithValue("@RoomType", txtRoomType.Text);
                cmd.Parameters.AddWithValue("@RoomPrice", txtRoomPrice.Text);



                cmd.Parameters.AddWithValue("@id", int.Parse(txtId.Text));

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

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM bill";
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

                    string query = "DELETE FROM bill WHERE id=@id";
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
    }
}
