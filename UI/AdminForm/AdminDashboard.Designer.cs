namespace ui3.AdminForm
{
    partial class AdminDashboard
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
            panel1 = new Panel();
            txtRevenueMonth = new TextBox();
            label5 = new Label();
            txtInvoiceToday = new TextBox();
            txtRevenue = new TextBox();
            txtInvoice = new TextBox();
            txtTable = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(txtRevenueMonth);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtInvoiceToday);
            panel1.Controls.Add(txtRevenue);
            panel1.Controls.Add(txtInvoice);
            panel1.Controls.Add(txtTable);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(2, 3);
            panel1.Name = "panel1";
            panel1.Size = new Size(1019, 602);
            panel1.TabIndex = 0;
            // 
            // txtRevenueMonth
            // 
            txtRevenueMonth.BorderStyle = BorderStyle.None;
            txtRevenueMonth.Location = new Point(846, 96);
            txtRevenueMonth.Name = "txtRevenueMonth";
            txtRevenueMonth.Size = new Size(125, 20);
            txtRevenueMonth.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(823, 46);
            label5.Name = "label5";
            label5.Size = new Size(180, 25);
            label5.TabIndex = 8;
            label5.Text = "Doanh thu tháng này";
            // 
            // txtInvoiceToday
            // 
            txtInvoiceToday.BorderStyle = BorderStyle.None;
            txtInvoiceToday.Location = new Point(652, 96);
            txtInvoiceToday.Name = "txtInvoiceToday";
            txtInvoiceToday.Size = new Size(125, 20);
            txtInvoiceToday.TabIndex = 7;
            // 
            // txtRevenue
            // 
            txtRevenue.BorderStyle = BorderStyle.None;
            txtRevenue.Location = new Point(451, 96);
            txtRevenue.Name = "txtRevenue";
            txtRevenue.Size = new Size(125, 20);
            txtRevenue.TabIndex = 6;
            // 
            // txtInvoice
            // 
            txtInvoice.BorderStyle = BorderStyle.None;
            txtInvoice.Location = new Point(254, 96);
            txtInvoice.Name = "txtInvoice";
            txtInvoice.Size = new Size(125, 20);
            txtInvoice.TabIndex = 5;
            // 
            // txtTable
            // 
            txtTable.BorderStyle = BorderStyle.None;
            txtTable.Location = new Point(28, 96);
            txtTable.Name = "txtTable";
            txtTable.Size = new Size(125, 20);
            txtTable.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(624, 46);
            label4.Name = "label4";
            label4.Size = new Size(180, 25);
            label4.TabIndex = 3;
            label4.Text = "Số hóa đơn hôm nay";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(435, 46);
            label3.Name = "label3";
            label3.Size = new Size(171, 25);
            label3.TabIndex = 2;
            label3.Text = "Doanh thu hôm nay";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(232, 46);
            label2.Name = "label2";
            label2.Size = new Size(183, 25);
            label2.TabIndex = 1;
            label2.Text = "Số hóa đơn đang mở";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.8F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(10, 46);
            label1.Name = "label1";
            label1.Size = new Size(203, 25);
            label1.TabIndex = 0;
            label1.Text = "Số bàn đang hoạt động";
            // 
            // AdminDashboard
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1057, 611);
            Controls.Add(panel1);
            Name = "AdminDashboard";
            Text = "AdminDashboard";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox txtTable;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox txtInvoiceToday;
        private TextBox txtRevenue;
        private TextBox txtInvoice;
        private TextBox txtRevenueMonth;
        private Label label5;
    }
}