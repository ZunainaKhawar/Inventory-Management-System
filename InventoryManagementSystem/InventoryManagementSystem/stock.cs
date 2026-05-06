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

namespace InventoryManagementSystem
{
    public partial class stock : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=INVENTORYDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

        public stock()
        {
            InitializeComponent();
        }

        private void stock_Load(object sender, EventArgs e)
        {
            LoadProductList();
            LoadHistory();
        }
        private void LoadProductList()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string query = "SELECT PRODUCTNAME FROM PRODUCTS";
                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataReader dr = cmd.ExecuteReader();
                while (dr.Read())
                {
                    comboBox1.Items.Add(dr["PRODUCTNAME"].ToString());
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand("exec GETCURRENTSTOCK '" + comboBox1.Text + "'", conn);
                stocktxtbox.Text = cmd.ExecuteScalar().ToString();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnstockin_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                
                string query = "exec MANAGESTOCK '" + comboBox1.Text + "', " + quantitytxtbox.Text + ", 'STOCK IN', 'COMPLETED'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Stock Added Successfully!");
                LoadHistory();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnstockout_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string query = "exec MANAGESTOCK '" + comboBox1.Text + "', " + quantitytxtbox.Text + ", 'STOCK OUT', 'COMPLETED'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Stock Issued Successfully!");
                LoadHistory();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }
        private void LoadHistory()
        {
            SqlDataAdapter sda = new SqlDataAdapter("exec VIEWHISTORY", conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1.DataSource = dt;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            suppliers supplierPage = new suppliers();
            supplierPage.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Order nextScreen = new Order();
            nextScreen.Show();
            this.Hide();
        }
        private void btnupdatestock_Click(object sender, EventArgs e)
        {
            try
            {
                string id = dataGridView1.CurrentRow.Cells[0].Value.ToString();

                if (conn.State == ConnectionState.Closed) conn.Open();
                string query = "exec UPDATESTOCKSTATUS " + id;

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Status Updated!");

                LoadHistory();
                UpdateCurrentStockDisplay();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }


        private void UpdateCurrentStockDisplay()
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                SqlCommand cmd = new SqlCommand("exec GETCURRENTSTOCK '" + comboBox1.Text + "'", conn);
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    stocktxtbox.Text = result.ToString();
                }
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }
    }
    }

