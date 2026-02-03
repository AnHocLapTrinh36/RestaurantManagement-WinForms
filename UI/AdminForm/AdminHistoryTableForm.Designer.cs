namespace ui3.AdminForm
{
    partial class AdminHistoryTableForm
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
            dgvListOrderItem = new DataGridView();
            panel2 = new Panel();
            btnFilter = new Button();
            dateOrder = new DateTimePicker();
            txtSearchFood = new TextBox();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListOrderItem).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvListOrderItem);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(1, 2);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1162, 912);
            panel1.TabIndex = 0;
            // 
            // dgvListOrderItem
            // 
            dgvListOrderItem.AllowUserToAddRows = false;
            dgvListOrderItem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListOrderItem.BackgroundColor = SystemColors.ButtonHighlight;
            dgvListOrderItem.BorderStyle = BorderStyle.None;
            dgvListOrderItem.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvListOrderItem.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListOrderItem.Location = new Point(7, 109);
            dgvListOrderItem.Margin = new Padding(3, 4, 3, 4);
            dgvListOrderItem.Name = "dgvListOrderItem";
            dgvListOrderItem.RowHeadersVisible = false;
            dgvListOrderItem.RowHeadersWidth = 51;
            dgvListOrderItem.RowTemplate.Height = 24;
            dgvListOrderItem.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListOrderItem.Size = new Size(1152, 794);
            dgvListOrderItem.TabIndex = 2;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnFilter);
            panel2.Controls.Add(dateOrder);
            panel2.Controls.Add(txtSearchFood);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(7, 10);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1154, 91);
            panel2.TabIndex = 0;
            // 
            // btnFilter
            // 
            btnFilter.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnFilter.Location = new Point(695, 24);
            btnFilter.Margin = new Padding(3, 4, 3, 4);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(75, 36);
            btnFilter.TabIndex = 3;
            btnFilter.Text = "Lọc";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // dateOrder
            // 
            dateOrder.Location = new Point(476, 26);
            dateOrder.Margin = new Padding(3, 4, 3, 4);
            dateOrder.Name = "dateOrder";
            dateOrder.Size = new Size(200, 27);
            dateOrder.TabIndex = 2;
            // 
            // txtSearchFood
            // 
            txtSearchFood.Location = new Point(152, 29);
            txtSearchFood.Margin = new Padding(3, 4, 3, 4);
            txtSearchFood.Name = "txtSearchFood";
            txtSearchFood.Size = new Size(253, 27);
            txtSearchFood.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(4, 31);
            label1.Name = "label1";
            label1.Size = new Size(142, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm tên món";
            // 
            // AdminHistoryTableForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 920);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminHistoryTableForm";
            Text = "AdminHistoryTableForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListOrderItem).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DateTimePicker dateOrder;
        private System.Windows.Forms.TextBox txtSearchFood;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvListOrderItem;
    }
}