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
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();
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

        private void label14_Click(object sender, EventArgs e)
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

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }

        private void btnCloseLogin_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void billDGV_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
