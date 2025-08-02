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
    public partial class Selling : Form
    {
        public Selling()
        {
            InitializeComponent();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            home home = new home();
            home.Show();
            this.Hide();
        }

        private void btnCloseLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            Mobiles mob = new Mobiles();
            mob.Show();
            this.Hide();
        }

        private void label3_Click(object sender, EventArgs e)
        {
            Accessories acc = new Accessories();
            acc.Show();
            this.Hide();
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        SqlConnection Con = new SqlConnection(@"Data Source=LAPTOP-I5KG2UH9\SQLEXPRESS04;Initial Catalog=MobileshopMS;Integrated Security=True");
        private void populate()
        {
            Con.Open();
            String query = "select Mobile_brand,Mobile_model,Mobile_price from MobileTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            mobileDGV.DataSource = ds.Tables[0];
            Con.Close();
        }
        private void populateAccess()
        {
            Con.Open();
            String query = "select Accessorie_brand,Accessorie_model,Accessorie_price from AccessoriesTbl";
            SqlDataAdapter da = new SqlDataAdapter(query, Con);
            SqlCommandBuilder builder = new SqlCommandBuilder(da);
            var ds = new DataSet();
            da.Fill(ds);
            accessoriesDGV.DataSource = ds.Tables[0];
            Con.Close();

        }

        private void Selling_Load(object sender, EventArgs e)
        {
            populate();
            populateAccess();
        }

        private void mobileDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProduct.Text = mobileDGV.SelectedRows[0].Cells[0].Value.ToString() + mobileDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtPrice.Text = mobileDGV.SelectedRows[0].Cells[2].Value.ToString();
        }

        private void textBox8_TextChanged(object sender, EventArgs e)
        {

        }

        private void accessoriesDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            txtProduct.Text = accessoriesDGV.SelectedRows[0].Cells[0].Value.ToString() + accessoriesDGV.SelectedRows[0].Cells[1].Value.ToString();
            txtPrice.Text = accessoriesDGV.SelectedRows[0].Cells[2].Value.ToString();
        }

        int n=0, grdtotal = 0;
        private void btnAddToBill_Click(object sender, EventArgs e)
        {
            if (txtQantity.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Enter the Quantity");
            }
            else
            {
                int total = Convert.ToInt32(txtQantity.Text) * Convert.ToInt32(txtPrice.Text);
                
                DataGridViewRow newRow = new DataGridViewRow();
                newRow.CreateCells(billDGV);
                newRow.Cells[0].Value = txtBillId.Text;
                newRow.Cells[1].Value = txtProduct.Text;
                newRow.Cells[2].Value = txtPrice.Text;
                newRow.Cells[3].Value = txtQantity.Text;
                newRow.Cells[4].Value = total;
                billDGV.Rows.Add(newRow);
                n++;

                grdtotal = grdtotal + total;
                lblAmount.Text = "Rs." + grdtotal;
                
            }
            

            






        }

        
        int prodid, prodqty, prodprice, total, pos = 60;
        string prodname;
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            /*e.Graphics.DrawString("Mobile Shop", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Red, new Point(90,15));
            e.Graphics.DrawString("ID  PRODUCT  PRICE  QUANTITY  TOTAL", new Font("Century Gothic", 10, FontStyle.Bold), Brushes.Red, new Point(26,40));
            foreach (DataGridViewRow row in billDGV.Rows)
            {
                prodid = Convert.ToInt32(row.Cells["Column1"].Value);
                prodname = "" + row.Cells["Column2"].Value;
                prodprice = Convert.ToInt32(row.Cells["Column3"].Value);
                prodqty = Convert.ToInt32(row.Cells["Column4"].Value);
                total = Convert.ToInt32(row.Cells["Column5"].Value);
                e.Graphics.DrawString("" + prodid, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(26, pos));
                e.Graphics.DrawString("" + prodname, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(45, pos));
                e.Graphics.DrawString("" + prodprice, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(120, pos));
                e.Graphics.DrawString("" + prodqty, new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(170, pos));
                e.Graphics.DrawString("" + total , new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Blue, new Point(235, pos));
                pos = pos + 20;
            }


            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("", new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos + 50));
            e.Graphics.DrawString("Total: Rs" + grdtotal, new Font("Century Gothic", 12, FontStyle.Bold), Brushes.Crimson, new Point(50, pos+50));
            e.Graphics.DrawString("*********************Mobile Shop*********************", new Font("Century Gothic", 8, FontStyle.Bold), Brushes.Crimson, new Point(10, pos + 85));
            billDGV.Rows.Clear();
            billDGV.Refresh();
            pos = 100;
            grdtotal = 0;
            n = 0;*/
        }

        private void btnPrintBill_Click(object sender, EventArgs e)
        {
            printDocument1.DefaultPageSettings.PaperSize = new System.Drawing.Printing.PaperSize("pprnm", 285, 600);
            if (printPreviewDialog1.ShowDialog() == DialogResult.OK)
            {
                printDocument1.Print();
            }
        }

        private void printPreviewDialog1_Load(object sender, EventArgs e)
        {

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

        private void button1_Click(object sender, EventArgs e)
        {
            txtResult.Clear();
            txtResult.Text += "******************************************\n";
            txtResult.Text += "********Mobile Shop system********\n";
            txtResult.Text += "******************************************\n\n";
            txtResult.Text += "Date :" + DateTime.Now + "\n\n";

            /*for (int i = 0; i < billDGV.Rows.Count - 1; i++)
            {
                txtResult.Text = txtResult + "-";
                for (int j = 0; j < billDGV.Columns.Count; j++)
                {
                    txtResult.Text = txtResult.Text + billDGV.Rows[i].Cells[j].Value.ToString() + "       ";
                }
                txtResult.Text = txtResult + "\n";
                txtResult.Text = txtResult + "------------------------------------------------------------------------\n";
                txtResult.Text = txtResult + "\n";
            }*/


            /*txtResult.Text += "Prod.Id :" + txtBillId.Text + "\n\n";
            txtResult.Text += "Product :" + txtProduct.Text + "\n\n";
            txtResult.Text += "Price :" + txtPrice.Text + "\n\n";
            txtResult.Text += "Quantity :" + txtQantity.Text + "\n\n";*/

            

            txtResult.Text += "Total :" + grdtotal + "\n\n";
        }
    }
}
