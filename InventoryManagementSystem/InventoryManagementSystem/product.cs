using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace InventoryManagementSystem
{
    public partial class Product : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=INVENTORYDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

        public Product()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pidtxtbox.Text))
            {
                MessageBox.Show("Please select a product from the grid first!");
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "exec EDITPRODUCT " + pidtxtbox.Text + ", '" + pnametxt.Text + "', '" + comboBox1.Text + "', " + pricetxtbox.Text + ", " + quantitytxtbox.Text;

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Updated Successfully!");

                LoadData();
                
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



        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "exec ADDPRODUCT '" + pnametxt.Text + "', '" + comboBox1.Text + "', " + pricetxtbox.Text + ", " + quantitytxtbox.Text;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Added Successfully!");

                LoadData();

                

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

        
        private void LoadData()
        {
            try
            {
              
                string query = "SELECT * FROM PRODUCTS";
                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                
                dataGridView1p.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading grid: " + ex.Message);
            }
        }


        private void pnametxt_TextChanged(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btndlt_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(pidtxtbox.Text))
            {
                MessageBox.Show("Please select a product from the grid first!");
                return;
            }

            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();

                string query = "exec DELETEPRODUCT " + pidtxtbox.Text;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();

                MessageBox.Show("Product Deleted Successfully!");

                LoadData();   
               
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
       

        private void btnclear_Click(object sender, EventArgs e)
        {
            pidtxtbox.Clear();
            pnametxt.Clear();
            comboBox1.SelectedIndex = -1;
            pricetxtbox.Clear();
            quantitytxtbox.Clear();
        }

        private void dataGridView1p_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void psearchtxtbox_TextChanged(object sender, EventArgs e)
        {
            String query = "SELECT * FROM PRODUCTS WHERE PRODUCTNAME LIKE '" + psearchtxtbox.Text + "%'";
            SqlDataAdapter sda = new SqlDataAdapter(query, conn);
            DataTable dt = new DataTable();
            sda.Fill(dt);
            dataGridView1p.DataSource = dt;
        }

        private void dataGridView1p_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = this.dataGridView1p.Rows[e.RowIndex];
                pidtxtbox.Text = row.Cells["PRODUCTID"].Value.ToString();
                pnametxt.Text = row.Cells["PRODUCTNAME"].Value.ToString();
                comboBox1.Text = row.Cells["CATEGORY"].Value.ToString();
                pricetxtbox.Text = row.Cells["PRICE"].Value.ToString();
                quantitytxtbox.Text = row.Cells["QUANTITY"].Value.ToString();
            }
        }

        private void Product_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void button2_Click_1(object sender, EventArgs e)
        {
            suppliers supplierForm = new suppliers();
            supplierForm.Show();
            this.Hide();
        }
    }
}
    

