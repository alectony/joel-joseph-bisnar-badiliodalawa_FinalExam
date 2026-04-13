using Bisnar_AnthonyJohn_FinalExam;
using Mysqlx.Crud;
using MySqlX.XDevAPI;
using MySqlX.XDevAPI.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bisnar_AnthonyJohn_FinalExam
{
    public partial class StudentList : Form
    {
        public StudentList()
        {
            InitializeComponent();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void StudentList_Load(object sender, EventArgs e)
        {
            LoadStudents();
            comboBox1.Items.AddRange(new string[] { "Electronics", "Appliances", "Textiles" });
            comboBox1.SelectedIndex = -1;
        }

        private void LoadStudents()
        {
            string search = searchtxt.Text.Trim();

            DBConnect db = new DBConnect();

            try
            {
                db.Open();

                string query = @"SELECT id, product_no, product_name, category, qty FROM products WHERE product_no LIKE @search OR product_name LIKE @search OR category LIKE @search OR qty LIKE @search";

                MySql.Data.MySqlClient.MySqlCommand cmd = new MySql.Data.MySqlClient.MySqlCommand(query, db.Connection);
                cmd.Parameters.AddWithValue("@search", "%" + search + "%");
                MySql.Data.MySqlClient.MySqlDataAdapter adapter = new MySql.Data.MySqlClient.MySqlDataAdapter(cmd);
                System.Data.DataTable table = new System.Data.DataTable();
                adapter.Fill(table);
                dataGridView1.DataSource = table;
                dataGridView1.Columns["id"].HeaderText = "Product ID";
                dataGridView1.Columns["product_no"].HeaderText = "Product Number";
                dataGridView1.Columns["product_name"].HeaderText = "Product Name";
                dataGridView1.Columns["category"].HeaderText = "Category";
                dataGridView1.Columns["qty"].HeaderText = "Quantity";

                adapter.Dispose();
                cmd.Dispose();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                // Transfer values to controls
                idtxt.Text = row.Cells["id"].Value.ToString();
                pronotxt.Text = row.Cells["product_no"].Value.ToString();
                pronatxt.Text = row.Cells["product_name"].Value.ToString();
                comboBox1.Text = row.Cells["category"].Value.ToString();
                numericUpDown1.Text = row.Cells["qty"].Value.ToString();
            }
        }

        



        private void button2_Click(object sender, EventArgs e)
        {
            //Declare inputs
            string productno = pronotxt.Text.Trim();
            string productname = pronatxt.Text.Trim();
            string category = comboBox1.SelectedItem.ToString();
            string quantity = numericUpDown1.ToString();
            int ID;
            // Validate ID
            if (!int.TryParse(idtxt.Text.Trim(), out ID))
            {
                MessageBox.Show("Please Click Record to Update");
                return;
            }
            // Validate inputs
            if (string.IsNullOrEmpty(productno) || string.IsNullOrEmpty
            (productname) ||
            string.IsNullOrEmpty(category) || string.IsNullOrEmpty(quantity))
            {
                MessageBox.Show("Please fill all fields.");
                return;
            }

            //Call connection string
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                string query = @"UPDATE students SET product_no=@product_no, product_name=@product_name, category=@category, qty=@qty WHERE id=@id";
                // Create the command
                using (var cmd = new MySql.Data.MySqlClient.MySqlCommand(query,
                db.Connection))
                {
                    // Add parameters
                    cmd.Parameters.AddWithValue("@id", idtxt.Text);
                    cmd.Parameters.AddWithValue("@product_no", pronotxt.Text);
                    cmd.Parameters.AddWithValue("@product_name", pronatxt.Text);
                    cmd.Parameters.AddWithValue("@category", comboBox1.Text);
                    cmd.Parameters.AddWithValue("@qty", numericUpDown1.Text);
                    // Execute the command
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Record Updated Successfully!");
                idtxt.Clear();
                pronatxt.Clear();
                pronotxt.Clear();
                comboBox1.Items.Clear();
                comboBox1.SelectedIndex = -1;
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }

        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            int ID;
            if (!int.TryParse(idtxt.Text.Trim(), out ID))
            {
                MessageBox.Show("Please select a student first.");
                return;
            }
            DialogResult result = MessageBox.Show("Are you sure you want to delete this product ? ", "Confirm Delete" , MessageBoxButtons.YesNo , MessageBoxIcon.Warning);
            if (result == DialogResult.No)
            {
                return;
            }
            DBConnect db = new DBConnect();
            try
            {
                db.Open();
                // SQL DELETE command
                string query = "DELETE FROM products WHERE id=@id";
                MySql.Data.MySqlClient.MySqlCommand cmd =
                new MySql.Data.MySqlClient.MySqlCommand(query,
                db.Connection);
                // Parameter
                cmd.Parameters.AddWithValue("@id", ID);
                // Execute delete
                cmd.ExecuteNonQuery();
            
                cmd.Dispose();
                MessageBox.Show("Student deleted successfully!");
                // Refresh DataGridView
                // Clear fields after UPDATE
                idtxt.Clear();
                pronotxt.Clear();
                pronatxt.Clear();
                comboBox1.Items.Clear();
                comboBox1.SelectedIndex = -1;
                LoadStudents();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
            finally
            {
                db.Close();
            }
        }
    }
}
