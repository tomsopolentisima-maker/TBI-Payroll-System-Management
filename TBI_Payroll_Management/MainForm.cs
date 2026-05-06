using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Linq.Expressions;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System.IO;
using Org.BouncyCastle.Math.EC.Multiplier;


namespace TBI_Payroll_Management
{
    public partial class MainForm : Form
    {
        MySqlConnection conn = new MySqlConnection("server=localhost;uid=root;password=rustan123@;database=rustan;");

        public MainForm()
        {
            InitializeComponent();
          
        }

        private void button3_Click(object sender, EventArgs e)
        {
            MainForm f2 = new MainForm();
            f2.Show();

        }


        private void button8_Click(object sender, EventArgs e)
        {

            Employee po = new Employee();
            po.Show();
            this.Close();
        }


        private void button9_Click(object sender, EventArgs e)

        {
            Salary pay = new Salary();
            pay.Show();
            this.Close();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            Payroll slip = new Payroll();
            slip.Show();
            this.Close();
        }


        private void button16_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to logout?",
                                                 "Logout",
                                                 MessageBoxButtons.YesNo);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

       
        private void button13_Click(object sender, EventArgs e)
        {
            Salary pay = new Salary();
            pay.Show();
            this.Close();
        }

        private void button14_Click_1(object sender, EventArgs e)
        {
            Payroll slip = new Payroll();
            slip.Show();
            this.Close();
        }

        private void button15_Click(object sender, EventArgs e)
        {
            Employee po = new Employee();
            po.Show();
            this.Close();
        }

      
    }
}

