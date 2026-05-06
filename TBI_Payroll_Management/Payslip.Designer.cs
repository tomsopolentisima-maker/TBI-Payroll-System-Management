namespace TBI_Payroll_Management
{
    partial class Payslip
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label8 = new System.Windows.Forms.Label();
            this.button6 = new System.Windows.Forms.Button();
            this.button5 = new System.Windows.Forms.Button();
            this.combo_text = new System.Windows.Forms.ComboBox();
            this.gross_text = new System.Windows.Forms.TextBox();
            this.label24 = new System.Windows.Forms.Label();
            this.basic_sal = new System.Windows.Forms.TextBox();
            this.hoursrate = new System.Windows.Forms.TextBox();
            this.label23 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.net_sal = new System.Windows.Forms.TextBox();
            this.tax_text = new System.Windows.Forms.TextBox();
            this.label18 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.hours_num = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.food_text = new System.Windows.Forms.TextBox();
            this.Pay_date1 = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label7 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.Name_text = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(789, 134);
            this.label8.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(76, 20);
            this.label8.TabIndex = 161;
            this.label8.Text = "Pay Date";
            // 
            // button6
            // 
            this.button6.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.button6.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button6.Location = new System.Drawing.Point(808, 616);
            this.button6.Name = "button6";
            this.button6.Size = new System.Drawing.Size(88, 34);
            this.button6.TabIndex = 159;
            this.button6.Text = "Print";
            this.button6.UseVisualStyleBackColor = false;
            this.button6.Click += new System.EventHandler(this.button6_Click);
            // 
            // button5
            // 
            this.button5.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.button5.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button5.Location = new System.Drawing.Point(731, 616);
            this.button5.Name = "button5";
            this.button5.Size = new System.Drawing.Size(71, 34);
            this.button5.TabIndex = 158;
            this.button5.Text = "Clear";
            this.button5.UseVisualStyleBackColor = false;
            this.button5.Click += new System.EventHandler(this.button5_Click);
            // 
            // combo_text
            // 
            this.combo_text.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.combo_text.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.combo_text.FormattingEnabled = true;
            this.combo_text.Location = new System.Drawing.Point(191, 134);
            this.combo_text.Name = "combo_text";
            this.combo_text.Size = new System.Drawing.Size(166, 27);
            this.combo_text.TabIndex = 156;
            this.combo_text.SelectedIndexChanged += new System.EventHandler(this.combo_Id_SelectedIndexChanged);
            // 
            // gross_text
            // 
            this.gross_text.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.gross_text.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.gross_text.Location = new System.Drawing.Point(191, 452);
            this.gross_text.Margin = new System.Windows.Forms.Padding(4);
            this.gross_text.Name = "gross_text";
            this.gross_text.Size = new System.Drawing.Size(278, 28);
            this.gross_text.TabIndex = 155;
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label24.Location = new System.Drawing.Point(32, 411);
            this.label24.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(129, 20);
            this.label24.TabIndex = 153;
            this.label24.Text = "Food Allowance:";
            // 
            // basic_sal
            // 
            this.basic_sal.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.basic_sal.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.basic_sal.Location = new System.Drawing.Point(191, 354);
            this.basic_sal.Margin = new System.Windows.Forms.Padding(4);
            this.basic_sal.Name = "basic_sal";
            this.basic_sal.Size = new System.Drawing.Size(278, 28);
            this.basic_sal.TabIndex = 152;
            // 
            // hoursrate
            // 
            this.hoursrate.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.hoursrate.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hoursrate.Location = new System.Drawing.Point(191, 303);
            this.hoursrate.Margin = new System.Windows.Forms.Padding(4);
            this.hoursrate.Name = "hoursrate";
            this.hoursrate.Size = new System.Drawing.Size(278, 28);
            this.hoursrate.TabIndex = 151;
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label23.Location = new System.Drawing.Point(32, 362);
            this.label23.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(102, 20);
            this.label23.TabIndex = 150;
            this.label23.Text = "Basic Salary:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label22.Location = new System.Drawing.Point(32, 311);
            this.label22.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(95, 20);
            this.label22.TabIndex = 149;
            this.label22.Text = "Hours Rate:";
            // 
            // net_sal
            // 
            this.net_sal.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.net_sal.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.net_sal.Location = new System.Drawing.Point(191, 590);
            this.net_sal.Margin = new System.Windows.Forms.Padding(4);
            this.net_sal.Name = "net_sal";
            this.net_sal.Size = new System.Drawing.Size(278, 28);
            this.net_sal.TabIndex = 146;
            // 
            // tax_text
            // 
            this.tax_text.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.tax_text.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.tax_text.Location = new System.Drawing.Point(191, 535);
            this.tax_text.Margin = new System.Windows.Forms.Padding(4);
            this.tax_text.Name = "tax_text";
            this.tax_text.Size = new System.Drawing.Size(278, 28);
            this.tax_text.TabIndex = 145;
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label18.Location = new System.Drawing.Point(31, 590);
            this.label18.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(89, 20);
            this.label18.TabIndex = 143;
            this.label18.Text = "Net Salary:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label19.Location = new System.Drawing.Point(31, 543);
            this.label19.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(40, 20);
            this.label19.TabIndex = 142;
            this.label19.Text = "Tax:";
            this.label19.Click += new System.EventHandler(this.label19_Click);
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label20.Location = new System.Drawing.Point(32, 460);
            this.label20.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(55, 20);
            this.label20.TabIndex = 141;
            this.label20.Text = "Gross:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(32, 265);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(57, 20);
            this.label4.TabIndex = 140;
            this.label4.Text = "Hours:";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(32, 180);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(133, 20);
            this.label5.TabIndex = 139;
            this.label5.Text = "Employee Name:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(32, 134);
            this.label6.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(109, 20);
            this.label6.TabIndex = 138;
            this.label6.Text = "Employee ID:";
            // 
            // hours_num
            // 
            this.hours_num.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.hours_num.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hours_num.Location = new System.Drawing.Point(191, 257);
            this.hours_num.Margin = new System.Windows.Forms.Padding(4);
            this.hours_num.Name = "hours_num";
            this.hours_num.Size = new System.Drawing.Size(278, 28);
            this.hours_num.TabIndex = 137;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 19.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(370, 20);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(205, 37);
            this.label2.TabIndex = 135;
            this.label2.Text = "Payslip Form";
            this.label2.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // food_text
            // 
            this.food_text.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.food_text.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.food_text.Location = new System.Drawing.Point(191, 403);
            this.food_text.Margin = new System.Windows.Forms.Padding(4);
            this.food_text.Name = "food_text";
            this.food_text.Size = new System.Drawing.Size(278, 28);
            this.food_text.TabIndex = 144;
            // 
            // Pay_date1
            // 
            this.Pay_date1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.Pay_date1.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Pay_date1.Location = new System.Drawing.Point(748, 180);
            this.Pay_date1.Margin = new System.Windows.Forms.Padding(4);
            this.Pay_date1.Name = "Pay_date1";
            this.Pay_date1.Size = new System.Drawing.Size(148, 28);
            this.Pay_date1.TabIndex = 163;
            this.Pay_date1.TextChanged += new System.EventHandler(this.Pay_date1_TextChanged);
            // 
            // button1
            // 
            this.button1.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.button1.Font = new System.Drawing.Font("Times New Roman", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.button1.Location = new System.Drawing.Point(826, 22);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(71, 34);
            this.button1.TabIndex = 164;
            this.button1.Text = "Exit";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(31, 83);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(269, 26);
            this.label1.TabIndex = 165;
            this.label1.Text = "Trends Beauty International";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Orange;
            this.panel1.Controls.Add(this.label7);
            this.panel1.Controls.Add(this.button6);
            this.panel1.Controls.Add(this.label3);
            this.panel1.Controls.Add(this.button5);
            this.panel1.Controls.Add(this.Name_text);
            this.panel1.Controls.Add(this.hours_num);
            this.panel1.Controls.Add(this.hoursrate);
            this.panel1.Controls.Add(this.basic_sal);
            this.panel1.Controls.Add(this.gross_text);
            this.panel1.Controls.Add(this.combo_text);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Controls.Add(this.food_text);
            this.panel1.Controls.Add(this.Pay_date1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label8);
            this.panel1.Controls.Add(this.tax_text);
            this.panel1.Controls.Add(this.net_sal);
            this.panel1.Controls.Add(this.label6);
            this.panel1.Controls.Add(this.label24);
            this.panel1.Controls.Add(this.label5);
            this.panel1.Controls.Add(this.label4);
            this.panel1.Controls.Add(this.label22);
            this.panel1.Controls.Add(this.label18);
            this.panel1.Controls.Add(this.label23);
            this.panel1.Controls.Add(this.label19);
            this.panel1.Controls.Add(this.label20);
            this.panel1.Location = new System.Drawing.Point(1, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(922, 678);
            this.panel1.TabIndex = 166;
            this.panel1.Paint += new System.Windows.Forms.PaintEventHandler(this.panel1_Paint);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(32, 493);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(241, 23);
            this.label7.TabIndex = 169;
            this.label7.Text = "Benefits and Tax Deduction";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(32, 219);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 23);
            this.label3.TabIndex = 168;
            this.label3.Text = "Earnings";
            // 
            // Name_text
            // 
            this.Name_text.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.Name_text.Font = new System.Drawing.Font("Times New Roman", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name_text.Location = new System.Drawing.Point(191, 180);
            this.Name_text.Margin = new System.Windows.Forms.Padding(4);
            this.Name_text.Name = "Name_text";
            this.Name_text.Size = new System.Drawing.Size(278, 28);
            this.Name_text.TabIndex = 167;
            // 
            // payslip
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(923, 678);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "payslip";
            this.Text = "payslip";
            this.Load += new System.EventHandler(this.payslip_Load);
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Button button6;
        private System.Windows.Forms.Button button5;
        private System.Windows.Forms.ComboBox combo_text;
        private System.Windows.Forms.TextBox gross_text;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.TextBox basic_sal;
        private System.Windows.Forms.TextBox hoursrate;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.TextBox net_sal;
        private System.Windows.Forms.TextBox tax_text;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.TextBox hours_num;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox food_text;
        private System.Windows.Forms.TextBox Pay_date1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox Name_text;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label3;
    }
}