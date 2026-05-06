using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Globalization;

namespace TBI_Payroll_Management
{
    public partial class Salary : Form
    {
        public Salary()
        {
            InitializeComponent();
        }

        private void combox_id_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT DISTINCT emp_name, salary_per_hrs, food_allowance , position FROM employee WHERE emp_id = @id";
                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@id", combox_id.Text);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            text_name.Text = reader["emp_name"].ToString();
                            text_hrsrate.Text = reader["salary_per_hrs"].ToString();
                            text_food.Text = reader["food_allowance"].ToString();
                            text_position.Text= reader["position"].ToString();
                        }
                        else
                        {
                            text_name.Clear();
                            text_hrsrate.Clear();
                            text_food.Clear();
                            text_position.Clear();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            if (combox_id.SelectedIndex != -1)
            {
                combox_id.DropDownStyle = ComboBoxStyle.DropDownList;
            }
            text_name.ReadOnly = true;
            text_hrsrate.ReadOnly = true;
            text_food.ReadOnly = true;
            text_gross.ReadOnly = true;
            text_basic.ReadOnly = true;
            text_tax.ReadOnly = true;
            text_netsalary.ReadOnly = true;
            text_hours.ReadOnly = true;
            text_position.ReadOnly = true;


            if (string.IsNullOrWhiteSpace(text_absences.Text))
            {
                text_absences.Text = "0";
            }
        }

        private void salary_Load(object sender, EventArgs e)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT emp_id FROM employee";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            combox_id.Items.Add(reader.GetInt32("emp_id"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)

        {
            DateTime start = Date_Start1.Value.Date;
            DateTime end = Date_End.Value.Date;

            if (end < start)
            {
                MessageBox.Show("End date must be after start date.");
                text_hours.Text = "0";
                return;
            }
            int totalDays = (end - start).Days + 1;

          
            if (totalDays > 31)
            {
                MessageBox.Show("Date range must not exceed 1 month.");
                text_hours.Text = "0";
                return;
            }

            
            int fullWeeks = totalDays / 7;
            int remainingDays = totalDays % 7;

            int workDays = fullWeeks * 6;

            for (int i = 0; i < remainingDays; i++)
            {
                DateTime current = start.AddDays(fullWeeks * 7 + i);

                if (current.DayOfWeek != DayOfWeek.Sunday)
                {
                    workDays++;
                }
            }

            int totalHours = workDays * 8;
            int absences;

            if (!int.TryParse(text_absences.Text, out absences))
            {
                absences = 0;
            }

            if (absences > workDays)
            {
                MessageBox.Show("Absences cannot exceed total working days.");
                return;
            }

            int absenceHours = absences * 8;
            totalHours -= absenceHours;

            if (totalHours < 0)
            {
                totalHours = 0;
            }

            
            text_hours.Text = totalHours.ToString();
          
        

            int hours;
            double rate, food;

            if (!int.TryParse(text_hours.Text, out hours))
            {
                MessageBox.Show("Please Enter Valid Hours.");
                text_hours.Focus();
                return;
            }

            double.TryParse(text_hrsrate.Text, out rate);
            double.TryParse(text_food.Text, out food);
            

            double basicSalary = hours * rate;
            double gross = basicSalary + food;
            double tax = gross * 0.10;
            double net = gross - tax;

            text_basic.Text = basicSalary.ToString("F2");
            text_gross.Text = gross.ToString("F2");
            text_tax.Text = tax.ToString("F2");
            text_netsalary.Text = net.ToString("F2");
         



        }
       

        private void button5_Click(object sender, EventArgs e)
        {
            int unpaidLeave = 0;

            if (!string.IsNullOrWhiteSpace(text_absences.Text))
            {
                int.TryParse(text_absences.Text, out unpaidLeave);
            }


            string connStr = "server=localhost;user id=root;password=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connStr))
                {
                    conn.Open();

                    MySqlTransaction trans = conn.BeginTransaction();

                    string query = @"INSERT INTO payslip
        (Emp_ID, Emp_Name, Hours, Hours_Rate, Basic_Salary, Food_Allowance, Gross, Tax_Deduction, Net_Salary, Pay_Start, Pay_End, Pay_Date, Position, Unpaid_Leave) 
        VALUES 
        (@Emp_ID, @Emp_Name, @Hours, @Hours_Rate, @Basic_Salary, @Food_Allowance, @Gross, @Tax_Deduction, @Net_Salary, @Pay_Start, @Pay_End, @Pay_Date, @Position, @Unpaid_Leave)";

                    MySqlCommand cmd = new MySqlCommand(query, conn, trans);


                    cmd.Parameters.AddWithValue("@Emp_ID", combox_id.Text);
                    cmd.Parameters.AddWithValue("@Emp_Name", text_name.Text);
                    cmd.Parameters.AddWithValue("@Hours", text_hours.Text);
                    cmd.Parameters.AddWithValue("@Hours_Rate", text_hrsrate.Text);
                    cmd.Parameters.AddWithValue("@Basic_Salary", text_basic.Text);
                    cmd.Parameters.AddWithValue("@Food_Allowance", text_food.Text);
                    cmd.Parameters.AddWithValue("@Gross", text_gross.Text);
                    cmd.Parameters.AddWithValue("@Tax_Deduction", text_tax.Text);
                    cmd.Parameters.AddWithValue("@Net_Salary", text_netsalary.Text);
                    cmd.Parameters.AddWithValue("@Pay_Start", Date_Start1.Value.Date);
                    cmd.Parameters.AddWithValue("@Pay_End", Date_End.Value.Date);
                    cmd.Parameters.AddWithValue("@Pay_Date", Pay_Date.Value.Date);
                    cmd.Parameters.AddWithValue("@Unpaid_Leave", text_absences.Text);
                    cmd.Parameters.AddWithValue("@Position", text_position.Text);

                    cmd.ExecuteNonQuery();

                    trans.Commit();

                    MessageBox.Show("Data saved successfully!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            MainForm po = new MainForm();
            po.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            combox_id.SelectedIndex = -1;
            combox_id.Text = "";
            combox_id.DropDownStyle = ComboBoxStyle.DropDown;
            text_name.Clear();
            text_hours.Clear();
            text_basic.Clear();
            text_food.Clear();
            text_gross.Clear();
            text_hrsrate.Clear();
            text_netsalary.Clear();
            text_tax.Clear();
            text_absences.Clear();
            text_position.Clear();
        }

       
    }
}


