using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace TBI_Payroll_Management
{
    public partial class Employee : Form
    {
        public Employee()
        {
            InitializeComponent();
        }

      




        private void button2_Click(object sender, EventArgs e)
        {
            


            string contact1 = FormatPNGNumber(contact_number.Text);
            string contact2 = FormatPNGNumber(phone_number.Text);

          
            if (contact1 == "")
            {
                MessageBox.Show("Invalid Primary Contact Number");
                return;
            }

            if (phone_number.Text != "" && contact2 == "")
            {
                MessageBox.Show("Invalid Secondary Contact Number");
                return;
            }

            string connStr = "server=localhost;user id=root;password=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    string query = @"INSERT INTO employee 
(emp_id, emp_name, gender, date_birth, civil_status, nationality, email_add, home_address, position, date_hired, salary_per_hrs, food_allowance, contact_name, relationship, contact_num, phone_number) 
VALUES 
(@emp_id, @emp_name, @gender, @date_birth, @civil_status, @nationality, @email_add, @home_address, @position, @date_hired, @salary_per_hrs, @food_allowance, @contact_name, @relationship, @contact_num, @phone_number)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@emp_id", emp_id.Text);
                        cmd.Parameters.AddWithValue("@emp_name", emp_name.Text);
                        cmd.Parameters.AddWithValue("@gender", combo_gender.Text);
                        cmd.Parameters.AddWithValue("@date_birth", date_birth.Value.Date);
                        cmd.Parameters.AddWithValue("@civil_status", combo_status.Text);
                        cmd.Parameters.AddWithValue("@nationality", nationality.Text);
                        cmd.Parameters.AddWithValue("@email_add", email_add.Text);
                        cmd.Parameters.AddWithValue("@home_address", Home_address.Text);
                        cmd.Parameters.AddWithValue("@position", combo_position.Text);
                        cmd.Parameters.AddWithValue("@date_hired", date_start_text.Value.Date);
                        cmd.Parameters.AddWithValue("@salary_per_hrs", salary_per_hrs.Text);
                        cmd.Parameters.AddWithValue("@food_allowance", food_allowance.Text);
                        cmd.Parameters.AddWithValue("@contact_name", contact_name.Text);
                        cmd.Parameters.AddWithValue("@relationship", combo_relation.Text);
                        cmd.Parameters.AddWithValue("@contact_num", contact1);
                        cmd.Parameters.AddWithValue("@phone_number", contact2 == "" ? (object)DBNull.Value : contact2);
                        cmd.Parameters.AddWithValue("@monthy_salary", monthly_salary.Text);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Data saved successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: You must complete all the details" + ex.Message);
            }

        

        }


        private string FormatPNGNumber(string input)
        {
            string digits = Regex.Replace(input, @"\D", "");

            if (digits.StartsWith("675"))
            {
                digits = digits.Substring(3);
            }

            if (!Regex.IsMatch(digits, @"^7\d{8}$"))
            {
                return ""; 
            }

            return "+675" + digits;
        }



        private void button1_Click(object sender, EventArgs e)
        {
            getdata();
        }
        public void getdata()
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";
            MySqlConnection conn = new MySqlConnection(connString);
            conn.Open();
            string query = "Select * from rustan.employee;";
            MySqlCommand cmd = new MySqlCommand(query, conn);
            MySqlDataReader reader = cmd.ExecuteReader();
            DataTable dt = new DataTable();
            dt.Load(reader);
            dataGridView1.DataSource = dt;
            conn.Close();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            MainForm po = new MainForm();
            po.Show();
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            emp_id.Clear();
            emp_name.Clear();
            email_add.Clear();
            combo_gender.SelectedItem = null;
            salary_per_hrs.Clear();
            food_allowance.Clear();
            combo_status.SelectedItem = null;
            contact_number.Clear();
            nationality.Clear();
            Home_address.Clear();
            contact_name.Clear();
            phone_number.Clear();
            combo_relation.SelectedItem = null;
            monthly_salary.Clear();
            combo_position.SelectedIndex = -1;

            GenerateID();
        }
        private bool IsEmployeeIDExists(int empID)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();

                string query = "SELECT COUNT(*) FROM employee WHERE emp_id = @id";
                MySqlCommand cmd = new MySqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", empID);

                int count = Convert.ToInt32(cmd.ExecuteScalar());
                return count > 0;
            }
        }

        private void emp_id_TextChanged(object sender, EventArgs e)
        {
            
        }


        private void GenerateID()
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            using (MySqlConnection conn = new MySqlConnection(connString))
            {
                conn.Open();
                string query = "SELECT IFNULL(MAX(emp_id),0) + 1 FROM employee";
                MySqlCommand cmd = new MySqlCommand(query, conn);

                emp_id.Text = cmd.ExecuteScalar().ToString();
            }
        }
        private void Employee_Load(object sender, EventArgs e)
        {
            combo_position.Items.Add("Manager");
            combo_position.Items.Add("Receptionist");
            combo_position.Items.Add("Stylist");
            combo_position.Items.Add("Salon Assistant");
            combo_position.Items.Add("Barber");

            GenerateID();
        }
        private void ComputeSalary()
        {
            double rate;
          

            if (double.TryParse(salary_per_hrs.Text, out rate))
            {
                double monthly = rate * 208;
                monthly_salary.Text = monthly.ToString("F2");

                salary_per_hrs.Text = rate.ToString("F2");
            }
           
        }
       

        private void email_add_TextChanged(object sender, EventArgs e)
        {

            string username = email_add.Text.Split('@')[0];
            email_add.Text = username + "@gmail.com";

        }

        private void contact_number_TextChanged(object sender, EventArgs e)
        {
            string digits = System.Text.RegularExpressions.Regex.Replace(contact_number.Text, @"\D", "");

         
            if (digits.StartsWith("675"))
            {
                digits = digits.Substring(3);
            }

           
            if (digits.Length > 9)
            {
                digits = digits.Substring(0, 9);
            }

            string formatted = "+675 ";

            if (digits.Length > 0)
            {
                if (digits.Length <= 4)
                {
                    formatted += digits;
                }
                else
                {
                    formatted += digits.Substring(0, 4) + " " + digits.Substring(4);
                }
            }

            int selectionStart = contact_number.SelectionStart;
            contact_number.TextChanged -= contact_number_TextChanged;
            contact_number.Text = formatted;
            contact_number.SelectionStart = contact_number.Text.Length;
            contact_number.TextChanged += contact_number_TextChanged;
        }

        

        private void combo_position_SelectedIndexChanged(object sender, EventArgs e)
        {

        
            string position = combo_position.Text;

            if (string.IsNullOrEmpty(position))
            {
                salary_per_hrs.Clear();
                food_allowance.Clear();
                return;
            }

            
            if (position == "Manager")
            {
                salary_per_hrs.Text = "50";
                food_allowance.Text = "3000.00";
            }
            else if (position == "Receptionist")
            {
                salary_per_hrs.Text = "40";
                food_allowance.Text = "0.00";
            }
            else if (position == "Stylist")
            {
                salary_per_hrs.Text = "35";
                food_allowance.Text = "0.00";
            }
            else if (position == "Salon Assistant")
            {
                salary_per_hrs.Text = "25";
                food_allowance.Text = "0.00";
            }
            else if (position == "Barber")
            {
                salary_per_hrs.Text = "25";
                food_allowance.Text = "0.00";
            }

            ComputeSalary();
            food_allowance.ReadOnly = true;
        
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {
            string digits = System.Text.RegularExpressions.Regex.Replace(phone_number.Text, @"\D", "");

            if (digits.StartsWith("675"))
            {
                digits = digits.Substring(3);
            }

            if (digits.Length > 9)
            {
                digits = digits.Substring(0, 9);
            }

        
            string formatted = "+675 ";

            if (digits.Length > 0)
            {
                if (digits.Length <= 4)
                {
                    formatted += digits;
                }
                else
                {
                    formatted += digits.Substring(0, 4) + " " + digits.Substring(4);
                }
            }

            int selectionStart = phone_number.SelectionStart;
            phone_number.TextChanged -= contact_number_TextChanged;
            phone_number.Text = formatted;
            phone_number.SelectionStart = phone_number.Text.Length;
            phone_number.TextChanged += contact_number_TextChanged;

        }

        private void food_allowance_TextChanged(object sender, EventArgs e)
        {
            if (double.TryParse(food_allowance.Text, out double value))
            {
                food_allowance.Text = value.ToString("F2");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        

     
       
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void search_text_TextChanged(object sender, EventArgs e)
        {

        }
    }
    
}


