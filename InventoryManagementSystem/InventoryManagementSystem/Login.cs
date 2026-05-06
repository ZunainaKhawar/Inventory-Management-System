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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace InventoryManagementSystem
{
    public partial class Login : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=INVENTORYDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");
        public Login()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            usernametxtbox.Clear();
            passwordtxtbox.Clear();
            usernametxtbox.Focus(); // Cursor wapas pehlay box pr aa jaye ga
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Login_Load(object sender, EventArgs e)
        {

        }

        private void btnlogin_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed)
                {
                    conn.Open();
                }

                
                string query = "exec CHECKLOGIN '" + usernametxtbox.Text + "', '" + passwordtxtbox.Text + "'";

                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    MessageBox.Show("Login Successful!");

                    // Next screen (product) par janay ka code
                    Product nextScreen = new Product();
                    nextScreen.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username or Password");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }

        }

        private void btnexit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void passcheckBox_CheckedChanged(object sender, EventArgs e)
        {
            if (passcheckBox.Checked)
            {
                passwordtxtbox.UseSystemPasswordChar = false;
            }
            else
            {
                passwordtxtbox.UseSystemPasswordChar = true;
            }
        }
    }
}

