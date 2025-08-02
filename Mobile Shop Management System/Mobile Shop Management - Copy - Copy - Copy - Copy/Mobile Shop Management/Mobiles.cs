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
    public partial class Mobiles : Form
    {
        public Mobiles()
        {
            InitializeComponent();
        }
        SqlConnection Con = new SqlConnection(@"Data Source=LAPTOP-I5KG2UH9\SQLEXPRESS04;Initial Catalog=MobileshopMS;Integrated Security=True");
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtModel.Text == "" || txtPrice.Text == "" || txtStock.Text == "" || txtCam.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String sql = "insert into MobileTbl values(" + txtId.Text + ",'" + cbmBrand.SelectedItem + "','" + txtModel.Text + "'," + txtPrice.Text + "," + txtStock.Text + "," + cmbRam.SelectedItem.ToString() + "," + cmbRom.SelectedItem.ToString() + "," + txtCam.Text + ")";
                    SqlCommand cmd = new SqlCommand(sql, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mobile Added Successfully");
                    Con.Close();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnCloseLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private void populate()
        {
            Con.Open();
            String query = "select * from MobileTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            mobileDGV.DataSource = ds.Tables[0];
            Con.Close();
        }

        private void Mobiles_Load(object sender, EventArgs e)
        {
            populate();
        }

        private void mobileDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtId.Text = mobileDGV.SelectedRows[0].Cells[0].Value.ToString();
            cbmBrand.SelectedItem = mobileDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtModel.Text = mobileDGV.SelectedRows[0].Cells[2].Value.ToString();
            txtPrice.Text = mobileDGV.SelectedRows[0].Cells[3].Value.ToString();
            txtStock.Text = mobileDGV.SelectedRows[0].Cells[4].Value.ToString();
            cmbRam.SelectedItem = mobileDGV.SelectedRows[0].Cells[5].Value.ToString();
            cmbRom.SelectedItem = mobileDGV.SelectedRows[0].Cells[6].Value.ToString();
            txtCam.Text = mobileDGV.SelectedRows[0].Cells[7].Value.ToString();

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtId.Text = "";
            cbmBrand.SelectedItem = "";
            txtModel.Text = "";
            txtPrice.Text = "";
            txtStock.Text = "";
            cmbRam.SelectedItem = "";
            cmbRom.SelectedItem = "";
            txtCam.Text = "";
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "")
            {
                MessageBox.Show("Enter the mobile to be deleted");
            }
            else
            {
                try
                {
                    Con.Open();
                    string query = "delete from MobileTbl where Mobile_id=" + txtId.Text + "";
                    SqlCommand cmd = new SqlCommand(query, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mobile Deleted");
                    Con.Close();
                    populate();
                }
                catch (Exception Ex)
                {
                    MessageBox.Show(Ex.Message);
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtId.Text == "" || txtModel.Text == "" || txtPrice.Text == "" || txtStock.Text == "" || txtCam.Text == "")
            {
                MessageBox.Show("Missing Information");
            }
            else
            {
                try
                {
                    Con.Open();
                    String sql = "update MobileTbl set Mobile_brand='" + cbmBrand.SelectedItem + "',Mobile_model='" + txtModel.Text + "',Mobile_price=" + txtPrice.Text + ",Mobile_stock=" + txtStock.Text + ",Mobile_ram=" + cmbRam.SelectedItem.ToString() + ",Mobile_rom=" + cmbRom.SelectedItem.ToString() + ",Mobile_cam=" + txtCam.Text + " where Mobile_id=" + txtId.Text + "";
                    SqlCommand cmd = new SqlCommand(sql, Con);
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Mobile Updated Successfully");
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

        private void label3_Click(object sender, EventArgs e)
        {
            Accessories acc = new Accessories();
            acc.Show();
            this.Hide();
        }

        private void label4_Click(object sender, EventArgs e)
        {
            Selling sell = new Selling();
            sell.Show();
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

        private void label15_Click(object sender, EventArgs e)
        {
            Report report = new Report();
            report.Show();
            this.Hide();
        }
    }
}
