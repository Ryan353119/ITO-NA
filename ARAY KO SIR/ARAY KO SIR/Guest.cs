using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ARAY_KO_SIR
{
    public partial class Guest : Form
    {
        public Guest()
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

        private void txtRoomType_TextChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";

            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "INSERT INTO guest (Id, Name, Age, Phone, Address) " +
                               "VALUES (@Id, @Name, @Age, @Phone, @Address)";

                MySqlCommand cmd = new MySqlCommand(query, conn);


                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Id", txtId.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);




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
            txtName.Clear();
            txtAge.Clear();
            txtId.Clear();
            txtPhone.Clear();
            txtAddress.Clear();








            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            conn.Open();

            string query = "INSERT INTO guest ( Name, Age, Id, Phone, Address) " +
                           "VALUES ( @Name, @Age, @Id, @Phone, @Address)";

            MySqlCommand cmd = new MySqlCommand(query, conn);


            cmd.Parameters.AddWithValue("@Name", txtName.Text);
            cmd.Parameters.AddWithValue("@Age", txtAge.Text);
            cmd.Parameters.AddWithValue("@Id", txtId.Text);
            cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@Address", txtAddress.Text);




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

                string query = "UPDATE guest SET  Name=@Name, Age=@Age, Phone=@Phone, Address=@Address WHERE id=@id";

                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@Name", txtName.Text);
                cmd.Parameters.AddWithValue("@Age", txtAge.Text);
                cmd.Parameters.AddWithValue("@Phone", txtPhone.Text);
                cmd.Parameters.AddWithValue("@Address", txtAddress.Text);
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

                    string query = "DELETE FROM guest WHERE id=@id";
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

        private void btnDisplay_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM guest";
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
    }
}
