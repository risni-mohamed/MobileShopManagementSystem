using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace Mobile_Shop_Management
{
    public partial class Accessories : Form
    {
        public Accessories()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=LAPTOP-I5KG2UH9\SQLEXPRESS04;Initial Catalog=MobileshopMS;Integrated Security=True");
        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnCloseAccessories_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void populate()
        {
            Con.Open();
            String query = "select * from AccessoriesTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            accessoriesDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void btnAAdd_Click(object sender, EventArgs e)
        {
            if (txtAId.Text == "" || txtABrand.Text == "" || txtAModel.Text == "" || txtStock.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String sql = "insert into AccessoriesTbl values(" + txtAId.Text + ",'" + txtABrand.Text + "','" + txtAModel.Text + "'," + txtPrice.Text + "," + txtStock.Text + ")";
                    SqlCommand cmd = new SqlCommand(sql, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Accessorie Added Successfully");
                    Con.Close();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void Accessories_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void btnAClear_Click(object sender, EventArgs e)
        {
            txtAId.Text = "";
            txtABrand.Text = "";
            txtAModel.Text = "";
            txtStock.Text = "";
            txtPrice.Text = "";
        }

        private void accessoriesDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtAId.Text = accessoriesDGV.SelectedRows[0].Cells[0].Value.ToString();
            txtABrand.Text = accessoriesDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtAModel.Text = accessoriesDGV.SelectedRows[0].Cells[2].Value.ToString();
            txtStock.Text = accessoriesDGV.SelectedRows[0].Cells[3].Value.ToString();
            txtPrice.Text = accessoriesDGV.SelectedRows[0].Cells[4].Value.ToString();
        }

        private void btnADelete_Click(object sender, EventArgs e)
        {
            if (txtAId.Text == "")
            {
                MessageBox.Show("Enter the Accessorie to be deleted");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "delete from AccessoriesTbl where Accessorie_id=" + txtAId.Text + "";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Accessorie Deleted");
                    Con.Close();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnAUpdate_Click(object sender, EventArgs e)
        {
            if (txtAId.Text == "" || txtABrand.Text == "" || txtAModel.Text == "" || txtPrice.Text == "" || txtStock.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String sql = "update AccessoriesTbl set Accessorie_brand='" + txtABrand.Text + "',Accessorie_model='" + txtAModel.Text + "',Accessorie_stock=" + txtStock.Text + ",Accessorie_price=" + txtPrice.Text + ", where Accessorie_id=" + txtAId.Text + "";
                    SqlCommand cmd = new SqlCommand(sql, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Accessorie Updated Successfully");
                    Con.Close();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            home home = new home();
            home.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Selling sell = new Selling();
            sell.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Mobiles mob = new Mobiles();
            mob.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void label14_Click(object sender, EventArgs e)
        {
            home home = new home();
            home.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label15_Click(object sender, EventArgs e)
        {
            Report report = new Report();
            report.Show();
            this.Hide();
        }
    }
}
