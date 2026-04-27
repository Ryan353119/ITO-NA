using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace ARAY_KO_SIR
{
    public partial class btnLogin : Form
    {
        public btnLogin()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connStr = "server=localhost;user id=root;password=;database=reservation_db;";
            MySqlConnection conn = new MySqlConnection(connStr);

            try
            {
                conn.Open();

                string query = "SELECT * FROM users WHERE username=@username AND password=@password";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@username", txtUsername.Text);
                cmd.Parameters.AddWithValue("@password", txtPassword.Text);

                MySqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    MessageBox.Show("Login Succesful!");


                    Form1 dashboard = new Form1();
                    dashboard.Show();
                    this.Hide();

                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
                conn.Close();
            }
            catch (Exception ex)

            { 
                MessageBox.Show("Error: " + ex.Message);
                           


            }
        }
    }
}
