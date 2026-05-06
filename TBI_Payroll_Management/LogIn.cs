using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace TBI_Payroll_Management
{
    public partial class Form1 : Form
    {
       
        public Form1()
        {
            InitializeComponent();
            password.UseSystemPasswordChar = true;

        }

        

        private void button1_Click_1(object sender, EventArgs e)
        {

            if (username.Text == "admin")
            {
                if (password.Text == "admin123")
                {
                    new MainForm().Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid Username and Password");
                }

            }
            else
            {
                MessageBox.Show("Invalid Username and Password");
            }
        }

       

        private void button2_Click_1(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            if (password.UseSystemPasswordChar == true)
            {
               
                password.UseSystemPasswordChar = false;
                Eye_open.Image = Properties.Resources.Eye_open;
            }
            else
            {
                
               password.UseSystemPasswordChar = true;
                Eye_open.Image = Properties.Resources.Eye_closed;
            }

        }

      

        private void password_TextChanged_1(object sender, EventArgs e)
        {
            password.BorderStyle = BorderStyle.FixedSingle;
            password.UseSystemPasswordChar = true;
            password.Font = new Font("Segoe UI", 10);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            Eye_open.Size = new Size(20, 20);
            Eye_open.SizeMode = PictureBoxSizeMode.Zoom;
            Eye_open.Cursor = Cursors.Hand;

        
            Eye_open.Location = new Point(
                password.Right - Eye_open.Width - 8,
                password.Top + (password.Height - Eye_open.Height) / 2);

            Eye_open.Location = new Point(
        password.Right - Eye_open.Width - 8,
        password.Top + (password.Height - Eye_open.Height) / 2);
            Eye_open.BringToFront();
        }
    }
}