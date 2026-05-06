using iTextSharp.text;
using iTextSharp.text.pdf;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TBI_Payroll_Management
{
    public partial class Payroll : Form
    {
        public Payroll()
        {
            InitializeComponent();
        }

        private void combo_emp_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = @"SELECT Emp_Name, Hours, Hours_Rate, Basic_Salary, Pay_date, 
                         Food_Allowance, Gross, Tax_Deduction, Net_Salary, Position, Unpaid_Leave
                         FROM payslip WHERE Emp_ID = @ID";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    if (combo_emp.SelectedItem == null)
                        return;

                    int id;

                    if (!int.TryParse(combo_emp.SelectedItem.ToString(), out id))
                    {
                        MessageBox.Show("Invalid Employee ID");
                        return;
                    }

                    cmd.Parameters.AddWithValue("@ID", id);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            emp_text.Text = reader["Emp_Name"].ToString();
                            num_hours.Text = reader["Hours"].ToString();
                            hour_rates.Text ="$" + reader["Hours_Rate"].ToString();
                            basic_salary.Text = "$" + reader["Basic_Salary"].ToString();
                            p_date.Value = (DateTime)reader["Pay_date"];
                            allowance_food.Text = "$" + reader["Food_Allowance"].ToString();
                            gross_income.Text = "$" + reader["Gross"].ToString();
                            tax_dec.Text = "$" + reader["Tax_Deduction"].ToString();
                            net_salary.Text = "$" + reader["Net_Salary"].ToString();
                            emp_position.Text = reader["Position"].ToString();
                            emp_absences.Text = reader["Unpaid_Leave"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("No record found!");
                        }
                        emp_text.ReadOnly = true;
                        num_hours.ReadOnly = true;
                        hour_rates.ReadOnly = true;     
                        basic_salary.ReadOnly = true;   
                        allowance_food.ReadOnly = true;
                        gross_income.ReadOnly = true;
                        tax_dec.ReadOnly = true;
                        net_salary.ReadOnly = true;
                        p_date.ShowUpDown = true; 
                        p_date.Enabled = false;
                        emp_position.ReadOnly = true;
                        emp_absences.ReadOnly = true;

                        if (combo_emp.SelectedIndex != -1)
                        {
                            combo_emp.DropDownStyle = ComboBoxStyle.DropDownList;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void Payroll_Load(object sender, EventArgs e)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = "SELECT Emp_ID FROM payslip";
                    MySqlCommand cmd = new MySqlCommand(query, conn);

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            combo_emp.Items.Add(reader.GetInt32("Emp_ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

            combo_emp.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void button18_Click(object sender, EventArgs e)
        {
            MainForm po = new MainForm();
            po.Show();
            this.Close();
        }

        private void button12_Click(object sender, EventArgs e)
        {
            try
            {
                {
                    string path = @"C:\Payslip\Payslip_" + combo_emp.Text + ".pdf";

                    Directory.CreateDirectory(@"C:\Payslip\");

                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));

                    doc.Open();

                    Paragraph title = new Paragraph("TRENDS BEAUTY INTERNATIONAL\n\n");
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    Paragraph PAY = new Paragraph("PAYSLIP FORM");
                    PAY.Alignment = Element.ALIGN_LEFT;
                    doc.Add(PAY);

                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("Employee ID: " + combo_emp.Text));
                    doc.Add(new Paragraph("Name Employee: " + emp_text.Text));
                    doc.Add(new Paragraph("Employee Position: " + emp_position.Text));
                    doc.Add(new Paragraph("Unpaid Leave: " + emp_absences.Text));
                    doc.Add(new Paragraph("Date Pay: " + p_date.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("EARNINGS"));
                    doc.Add(new Paragraph("Hours: " + num_hours.Text));
                    doc.Add(new Paragraph("Hours Rate:  " + hour_rates.Text));
                    doc.Add(new Paragraph("Basic Salary:  " + basic_salary.Text));
                    doc.Add(new Paragraph("Food Allowance: " + allowance_food.Text));
                    doc.Add(new Paragraph("Gross:  " + gross_income.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("BENEFITS AND TAX DEDUCTION"));
                    doc.Add(new Paragraph("Tax: " + tax_dec.Text));
                    doc.Add(new Paragraph("Net Salary:  " + net_salary.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("Gross: " + gross_income.Text));
                    doc.Add(new Paragraph("Net Salary: " + net_salary.Text));


                    doc.Close();

                    MessageBox.Show("PDF Exported Successfully!\nSaved in: " + path);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button17_Click(object sender, EventArgs e)
        {
            combo_emp.SelectedIndex = -1;
            combo_emp.Text = "";
            combo_emp.DropDownStyle = ComboBoxStyle.DropDown;
            emp_text.Clear();
            num_hours.Clear();
            hour_rates.Clear();
            basic_salary.Clear();
            allowance_food.Clear();
            gross_income.Clear();
            tax_dec.Clear();
            net_salary.Clear();
            p_date.Value = DateTime.Now;
            emp_position.Clear();
            emp_absences.Clear();
           
        }
    }
}
