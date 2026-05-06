using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryManagementSystem
{
    public partial class Order : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=INVENTORYDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");
        public Order()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void Order_Load(object sender, EventArgs e)
        {
            LoadProducts();
            comboBox2.Items.Clear();
            comboBox2.Items.Add("SALES");
            comboBox2.Items.Add("PURCHASE");

            comboBox3.Items.Clear();
            comboBox3.Items.Add("PENDING");
            comboBox3.Items.Add("SHIPPED");
            comboBox3.Items.Add("DELIVERED");
            comboBox3.Items.Add("COMPLETED");

            button3_Click(null, null);
        }

        private void LoadProducts()
        {
            if (conn.State == ConnectionState.Closed) conn.Open();
            comboBox1.Items.Clear();

            SqlCommand cmd = new SqlCommand("exec GET_UNIQUE_PRODUCTS", conn);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBox1.Items.Add(dr["PRODUCTNAME"].ToString());
            }
            conn.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
               
                string query = "exec CREATEORDER '" + comboBox1.Text + "', " + textBox2.Text + ", '" + comboBox2.Text + "', '" + comboBox3.Text + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Order Created!");
                button3_Click(null, null);
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand("exec TRACKORDER " + textBox1.Text, conn);
                object status = cmd.ExecuteScalar();

                if (status != null)
                {
                    comboBox3.Text = status.ToString();
                    MessageBox.Show("Current Status: " + status.ToString());
                }
                else { MessageBox.Show("Order ID not found!"); }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlDataAdapter sda = new SqlDataAdapter("exec VIEWHISTORY", conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView1.DataSource = dt; 
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            stock s = new stock();
            s.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
    textBox2.Clear();
    comboBox1.SelectedIndex = -1;
    comboBox2.SelectedIndex = -1;
    comboBox3.SelectedIndex = -1;
    textBox1.Focus();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Reports reportPage = new Reports();
            reportPage.Show();
            this.Hide();
        }
    }

    }

