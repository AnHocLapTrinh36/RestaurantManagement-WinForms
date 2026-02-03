namespace ui3
{
    partial class MenuForm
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
            btn = new Panel();
            flowLayoutPanel1 = new FlowLayoutPanel();
            panel3 = new Panel();
            label2 = new Label();
            txtSearch = new TextBox();
            cbArranges = new ComboBox();
            label1 = new Label();
            panel2 = new Panel();
            panel5 = new Panel();
            btnProcesscing = new Button();
            btnClear = new Button();
            lbTotalPrice = new Label();
            label5 = new Label();
            dgvInvoiceDetail = new DataGridView();
            panel4 = new Panel();
            cbTables = new ComboBox();
            label4 = new Label();
            dtpDateTime = new DateTimePicker();
            label3 = new Label();
            btn.SuspendLayout();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceDetail).BeginInit();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // btn
            // 
            btn.Controls.Add(flowLayoutPanel1);
            btn.Controls.Add(panel3);
            btn.Location = new Point(7, 9);
            btn.Name = "btn";
            btn.Size = new Size(756, 754);
            btn.TabIndex = 0;
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(5, 82);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(743, 644);
            flowLayoutPanel1.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(cbArranges);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(7, 5);
            panel3.Name = "panel3";
            panel3.Size = new Size(746, 64);
            panel3.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(342, 14);
            label2.Name = "label2";
            label2.Size = new Size(79, 23);
            label2.TabIndex = 3;
            label2.Text = "Tìm kiếm";
            label2.Click += label2_Click;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(438, 14);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(257, 23);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += textBox1_TextChanged;
            // 
            // cbArranges
            // 
            cbArranges.FormattingEnabled = true;
            cbArranges.Location = new Point(98, 11);
            cbArranges.Name = "cbArranges";
            cbArranges.Size = new Size(169, 31);
            cbArranges.TabIndex = 1;
            cbArranges.SelectedIndexChanged += cbArranges_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(21, 11);
            label1.Name = "label1";
            label1.Size = new Size(70, 23);
            label1.TabIndex = 0;
            label1.Text = "Sắp xếp";
            // 
            // panel2
            // 
            panel2.Controls.Add(panel5);
            panel2.Controls.Add(dgvInvoiceDetail);
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(769, 9);
            panel2.Name = "panel2";
            panel2.Size = new Size(498, 754);
            panel2.TabIndex = 1;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnProcesscing);
            panel5.Controls.Add(btnClear);
            panel5.Controls.Add(lbTotalPrice);
            panel5.Controls.Add(label5);
            panel5.Location = new Point(8, 626);
            panel5.Name = "panel5";
            panel5.Size = new Size(487, 125);
            panel5.TabIndex = 5;
            // 
            // btnProcesscing
            // 
            btnProcesscing.Location = new Point(256, 63);
            btnProcesscing.Name = "btnProcesscing";
            btnProcesscing.Size = new Size(218, 37);
            btnProcesscing.TabIndex = 3;
            btnProcesscing.Text = "Báo chế biến";
            btnProcesscing.UseVisualStyleBackColor = true;
            btnProcesscing.Click += button1_Click;
            // 
            // btnClear
            // 
            btnClear.Location = new Point(11, 63);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(218, 37);
            btnClear.TabIndex = 2;
            btnClear.Text = "Xóa tất cả";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lbTotalPrice
            // 
            lbTotalPrice.AutoSize = true;
            lbTotalPrice.Location = new Point(381, 20);
            lbTotalPrice.Name = "lbTotalPrice";
            lbTotalPrice.Size = new Size(60, 23);
            lbTotalPrice.TabIndex = 1;
            lbTotalPrice.Text = "0 VND";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 20);
            label5.Name = "label5";
            label5.Size = new Size(58, 23);
            label5.TabIndex = 0;
            label5.Text = "Tổng: ";
            // 
            // dgvInvoiceDetail
            // 
            dgvInvoiceDetail.AllowUserToAddRows = false;
            dgvInvoiceDetail.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInvoiceDetail.BackgroundColor = SystemColors.ButtonHighlight;
            dgvInvoiceDetail.BorderStyle = BorderStyle.None;
            dgvInvoiceDetail.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoiceDetail.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInvoiceDetail.Location = new Point(8, 113);
            dgvInvoiceDetail.Margin = new Padding(3, 5, 3, 5);
            dgvInvoiceDetail.Name = "dgvInvoiceDetail";
            dgvInvoiceDetail.RowHeadersVisible = false;
            dgvInvoiceDetail.RowHeadersWidth = 51;
            dgvInvoiceDetail.RowTemplate.Height = 24;
            dgvInvoiceDetail.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoiceDetail.Size = new Size(487, 501);
            dgvInvoiceDetail.TabIndex = 4;
            // 
            // panel4
            // 
            panel4.Controls.Add(cbTables);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(dtpDateTime);
            panel4.Controls.Add(label3);
            panel4.Location = new Point(3, 5);
            panel4.Name = "panel4";
            panel4.Size = new Size(492, 100);
            panel4.TabIndex = 0;
            panel4.Paint += panel4_Paint;
            // 
            // cbTables
            // 
            cbTables.FormattingEnabled = true;
            cbTables.Location = new Point(386, 19);
            cbTables.Name = "cbTables";
            cbTables.Size = new Size(83, 31);
            cbTables.TabIndex = 3;
            cbTables.SelectedIndexChanged += cbTables_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(341, 19);
            label4.Name = "label4";
            label4.Size = new Size(39, 23);
            label4.TabIndex = 2;
            label4.Text = "Bàn";
            label4.Click += label4_Click;
            // 
            // dtpDateTime
            // 
            dtpDateTime.Location = new Point(16, 55);
            dtpDateTime.Name = "dtpDateTime";
            dtpDateTime.Size = new Size(271, 30);
            dtpDateTime.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(16, 19);
            label3.Name = "label3";
            label3.Size = new Size(93, 23);
            label3.TabIndex = 0;
            label3.Text = "New Order";
            // 
            // MenuForm
            // 
            AutoScaleDimensions = new SizeF(9F, 23F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1281, 768);
            Controls.Add(panel2);
            Controls.Add(btn);
            Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            Name = "MenuForm";
            Text = "MenuForm";
            btn.ResumeLayout(false);
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInvoiceDetail).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel btn;
        private Panel panel3;
        private Panel panel2;
        private Panel panel4;
        private Label label1;
        private DataGridView dgvInvoiceDetail;
        private TextBox txtSearch;
        private ComboBox cbArranges;
        private Label label2;
        private Label label4;
        private DateTimePicker dtpDateTime;
        private Label label3;
        private ComboBox cbTables;
        private Panel panel5;
        private Button btnProcesscing;
        private Button btnClear;
        private Label lbTotalPrice;
        private Label label5;
        private FlowLayoutPanel flowLayoutPanel1;
    }
}