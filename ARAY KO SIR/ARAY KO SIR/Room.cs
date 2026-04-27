using MySql.Data.MySqlClient;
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

namespace ARAY_KO_SIR
{
    public partial class Room : Form
    {
        public Room()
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

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";

            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "INSERT INTO room (Id, Room_No, Room_Type) " +
                               "VALUES (@Id, @Room_No, @Room_Type)";

                MySqlCommand cmd = new MySqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
                cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
                cmd.Parameters.AddWithValue("@Id", txtId.Text);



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

            txtRoomNo.Clear();
            txtRoomType.Clear();
            txtId.Clear();






            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string query = "INSERT INTO booking ( Room_No, Room_Type, Id) " +
                           "VALUES ( @Room_No, @Room_Type, @Id)";

            MySqlCommand cmd = new MySqlCommand(query, conn);


            cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
            cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);



            cmd.ExecuteNonQuery();

            conn.Close();

            MessageBox.Show("Saved successfully!");
        }

        private void btnDisplay_Click(object sender, EventArgs e)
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

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "UPDATE room SET  Room_No=@Room_No, Room_Type=@Room_Type, WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Room_No", txtRoomNo.Text);
                cmd.Parameters.AddWithValue("@Room_Type", txtRoomType.Text);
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

                    string query = "DELETE FROM room WHERE id=@id";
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
