using System;
using System.Collections;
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
    public partial class suppliers : Form
    {
        SqlConnection conn = new SqlConnection(@"Data Source=localhost\SQLEXPRESS;Initial Catalog=INVENTORYDB;Integrated Security=True;Encrypt=False;TrustServerCertificate=True");

        public suppliers()
        {
            InitializeComponent();
        }


        private void suppliers_Load(object sender, EventArgs e)
        {
            LoadSuppliers();
        }

        private void btnsadd_Click(object sender, EventArgs e)
        {
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                
                string query = "exec ADDSUPPLIER '" + snametxtbox.Text + "', '" + contacttxtbox.Text + "', '" + addresstxtbox.Text + "', '" + companytxtbox.Text + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier Added Successfully!");
                LoadSuppliers();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnsedit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) { MessageBox.Show("Select a supplier first!"); return; }
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                
                string query = "exec EDITSUPPLIER " + textBox1.Text + ", '" + snametxtbox.Text + "', '" + contacttxtbox.Text + "', '" + addresstxtbox.Text + "', '" + companytxtbox.Text + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier Updated Successfully!");
                LoadSuppliers();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
       
    }

        private void btnsdelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) { MessageBox.Show("Select a supplier first!"); return; }
            try
            {
                if (conn.State == ConnectionState.Closed) conn.Open();
                string query = "exec DELETESUPPLIER " + textBox1.Text;
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                MessageBox.Show("Supplier Deleted!");
                LoadSuppliers();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
            finally { conn.Close(); }
        }

        private void btnsclear_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            snametxtbox.Clear();
            contacttxtbox.Clear();
            addresstxtbox.Clear();
            companytxtbox.Clear();

            ssearchtxtbox.Clear();
            LoadSuppliers();
        }
        private void LoadSuppliers()
        {
            try
            {
                string query = "SELECT * FROM SUPPLIERS";
                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);
                dataGridView2s.DataSource = dt;
            }
            catch (Exception ex) { MessageBox.Show("Error: " + ex.Message); }
        }

        private void dataGridView2s_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.dataGridView2s.Rows[e.RowIndex];
                textBox1.Text = row.Cells[0].Value.ToString();
                snametxtbox.Text = row.Cells[1].Value.ToString();
                contacttxtbox.Text = row.Cells[2].Value.ToString();
                addresstxtbox.Text = row.Cells[3].Value.ToString();
                companytxtbox.Text = row.Cells[4].Value.ToString();
            }
        }

        private void ssearchtxtbox_TextChanged(object sender, EventArgs e)
        {
            try
            {
               
                string query = "SELECT * FROM SUPPLIERS WHERE SupplierName LIKE '" + ssearchtxtbox.Text + "%'";

                SqlDataAdapter sda = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                sda.Fill(dt);

                dataGridView2s.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search Error: " + ex.Message);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Product productForm = new Product();
            productForm.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            stock stockForm = new stock();
            stockForm.Show();
            this.Hide();
        }
    }
}
