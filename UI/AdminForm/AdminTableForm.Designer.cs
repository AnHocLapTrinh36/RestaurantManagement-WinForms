namespace ui3.AdminForm
{
    partial class AdminTableForm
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
            flowLayoutPanel1 = new FlowLayoutPanel();
            pTable = new Panel();
            lTable = new Label();
            panel2 = new Panel();
            dgvOrder = new DataGridView();
            panel4 = new Panel();
            btnAdd = new Button();
            btnClear = new Button();
            lbPrice = new Label();
            btnPay = new Button();
            label4 = new Label();
            panel3 = new Panel();
            txtNumberTable = new Label();
            btnDelete = new Button();
            flowLayoutPanel1.SuspendLayout();
            pTable.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.Controls.Add(pTable);
            flowLayoutPanel1.Location = new Point(12, 6);
            flowLayoutPanel1.Margin = new Padding(3, 4, 3, 4);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(583, 892);
            flowLayoutPanel1.TabIndex = 4;
            flowLayoutPanel1.Paint += flowLayoutPanel1_Paint;
            // 
            // pTable
            // 
            pTable.Controls.Add(lTable);
            pTable.Location = new Point(10, 12);
            pTable.Margin = new Padding(10, 12, 10, 12);
            pTable.Name = "pTable";
            pTable.Size = new Size(200, 125);
            pTable.TabIndex = 0;
            pTable.Paint += pTable_Paint;
            // 
            // lTable
            // 
            lTable.AutoSize = true;
            lTable.Location = new Point(81, 45);
            lTable.Name = "lTable";
            lTable.Size = new Size(48, 20);
            lTable.TabIndex = 0;
            lTable.Text = "lTable";
            lTable.Click += lTable_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvOrder);
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(601, 1);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(464, 899);
            panel2.TabIndex = 3;
            // 
            // dgvOrder
            // 
            dgvOrder.AllowUserToAddRows = false;
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.BackgroundColor = SystemColors.ButtonHighlight;
            dgvOrder.BorderStyle = BorderStyle.None;
            dgvOrder.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.Location = new Point(7, 126);
            dgvOrder.Margin = new Padding(3, 4, 3, 4);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.RowHeadersVisible = false;
            dgvOrder.RowHeadersWidth = 51;
            dgvOrder.RowTemplate.Height = 24;
            dgvOrder.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrder.Size = new Size(448, 575);
            dgvOrder.TabIndex = 3;
            dgvOrder.CellContentClick += dgvOrder_CellContentClick;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnDelete);
            panel4.Controls.Add(btnAdd);
            panel4.Controls.Add(btnClear);
            panel4.Controls.Add(lbPrice);
            panel4.Controls.Add(btnPay);
            panel4.Controls.Add(label4);
            panel4.Location = new Point(3, 701);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(453, 186);
            panel4.TabIndex = 2;
            // 
            // btnAdd
            // 
            btnAdd.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnAdd.Location = new Point(215, 64);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(125, 45);
            btnAdd.TabIndex = 5;
            btnAdd.Text = "Thêm bàn ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnClear
            // 
            btnClear.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnClear.Location = new Point(29, 133);
            btnClear.Margin = new Padding(3, 4, 3, 4);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(125, 45);
            btnClear.TabIndex = 4;
            btnClear.Text = "Dọn";
            btnClear.UseVisualStyleBackColor = true;
            btnClear.Click += btnClear_Click;
            // 
            // lbPrice
            // 
            lbPrice.AutoSize = true;
            lbPrice.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            lbPrice.Location = new Point(358, 38);
            lbPrice.Name = "lbPrice";
            lbPrice.Size = new Size(54, 20);
            lbPrice.TabIndex = 2;
            lbPrice.Text = "0VND";
            // 
            // btnPay
            // 
            btnPay.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnPay.Location = new Point(29, 64);
            btnPay.Margin = new Padding(3, 4, 3, 4);
            btnPay.Name = "btnPay";
            btnPay.Size = new Size(125, 45);
            btnPay.TabIndex = 1;
            btnPay.Text = "Thanh toán";
            btnPay.UseVisualStyleBackColor = true;
            btnPay.Click += btnPay_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(43, 26);
            label4.Name = "label4";
            label4.Size = new Size(58, 25);
            label4.TabIndex = 0;
            label4.Text = "Tổng";
            // 
            // panel3
            // 
            panel3.BackColor = Color.Tomato;
            panel3.Controls.Add(txtNumberTable);
            panel3.Location = new Point(3, 4);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(455, 112);
            panel3.TabIndex = 0;
            // 
            // txtNumberTable
            // 
            txtNumberTable.AutoSize = true;
            txtNumberTable.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            txtNumberTable.Location = new Point(196, 40);
            txtNumberTable.Name = "txtNumberTable";
            txtNumberTable.Size = new Size(75, 25);
            txtNumberTable.TabIndex = 0;
            txtNumberTable.Text = "Số bàn";
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnDelete.Location = new Point(215, 133);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(125, 45);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Xóa bàn ";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // AdminTableForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1165, 914);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(panel2);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminTableForm";
            Text = "AdminTableForm";
            flowLayoutPanel1.ResumeLayout(false);
            pTable.ResumeLayout(false);
            pTable.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flowLayoutPanel1;
        private System.Windows.Forms.Panel pTable;
        private System.Windows.Forms.Label lTable;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvOrder;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label lbPrice;
        private System.Windows.Forms.Button btnPay;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label txtNumberTable;
        private Button btnClear;
        private Button btnAdd;
        private Button btnDelete;
    }
}