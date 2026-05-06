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
using System.Xml.Linq;


namespace TBI_Payroll_Management
{
    public partial class Payslip : Form
    {
        public Payslip()
        {
            InitializeComponent();
        }

        private void combo_Id_SelectedIndexChanged(object sender, EventArgs e)
        {
            string connString = "server=localhost;uid=root;pwd=rustan123@;database=rustan;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connString))
                {
                    conn.Open();

                    string query = @"SELECT Emp_Name, Hours, Hours_Rate, Basic_Salary, Pay_date, 
                         Food_Allowance, Gross, Tax_Deduction, Net_Salary 
                         FROM payslip WHERE Emp_ID = @ID";

                    MySqlCommand cmd = new MySqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@ID", Convert.ToInt32(combo_text.Text));

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            Name_text.Text = reader["Emp_Name"].ToString();
                            hours_num.Text = reader["Hours"].ToString();
                            hoursrate.Text = reader["Hours_Rate"].ToString();
                            basic_sal.Text = reader["Basic_Salary"].ToString();
                            Pay_date1.Text = reader["Pay_date"].ToString();
                            food_text.Text = reader["Food_Allowance"].ToString();
                            gross_text.Text = reader["Gross"].ToString();
                            tax_text.Text = reader["Tax_Deduction"].ToString();
                            net_sal.Text = reader["Net_Salary"].ToString();
                        }
                        else
                        {
                            MessageBox.Show("No record found!");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }


        }


        private void payslip_Load(object sender, EventArgs e)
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
                            combo_text.Items.Add(reader.GetInt32("Emp_ID"));
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            Name_text.Clear();
            hours_num.Clear();
            hoursrate.Clear();
            basic_sal.Clear();
            food_text.Clear();
            gross_text.Clear();
            tax_text.Clear();
            net_sal.Clear();
            Pay_date1.Clear();
            combo_text.Text = "";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MainForm pay = new MainForm();
            pay.Show();
            this.Close();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            try
            {
                {
                    string path = @"C:\Payslip\Payslip_" + combo_text.Text + ".pdf";

                    // Create folder if not exist
                    Directory.CreateDirectory(@"C:\Payslip\");

                    Document doc = new Document(PageSize.A4);
                    PdfWriter.GetInstance(doc, new FileStream(path, FileMode.Create));

                    doc.Open();

                    // Title
                    Paragraph title = new Paragraph("TRENDS BEAUTY INTERNATIONAL\n\n");
                    title.Alignment = Element.ALIGN_CENTER;
                    doc.Add(title);
                    Paragraph PAY = new Paragraph("PAYSLIP FORM");
                    PAY.Alignment = Element.ALIGN_LEFT;
                    doc.Add(PAY);

                    // Content
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("Employee ID: " + combo_text.Text));
                    doc.Add(new Paragraph("Name Employee: " + Name_text.Text));
                    doc.Add(new Paragraph("Date Pay: " + Pay_date1.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("EARNINGS"));
                    doc.Add(new Paragraph("Hours: " + hours_num.Text));
                    doc.Add(new Paragraph("Hours Rate: " + hoursrate.Text));
                    doc.Add(new Paragraph("Basic Salary: " + basic_sal.Text));
                    doc.Add(new Paragraph("Food Allowance: " + food_text.Text));
                    doc.Add(new Paragraph("Gross: " + gross_text.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("BENEFITS AND TAX DEDUCTION"));
                    doc.Add(new Paragraph("Tax: " + tax_text.Text));
                    doc.Add(new Paragraph("Net Salary: " + net_sal.Text));
                    doc.Add(new Paragraph("_____________________________________"));
                    doc.Add(new Paragraph("Gross: " + gross_text.Text));
                    doc.Add(new Paragraph("Net Salary: " + net_sal.Text));
                    

                    doc.Close();

                    MessageBox.Show("PDF Exported Successfully!\nSaved in: " + path);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Pay_date1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
    
 

 

