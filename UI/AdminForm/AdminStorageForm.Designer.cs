namespace ui3.AdminForm
{
    partial class AdminStorageForm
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
            dgvStorage = new DataGridView();
            panel2 = new Panel();
            btnDelete = new Button();
            txtSearch = new TextBox();
            label1 = new Label();
            panel3 = new Panel();
            btnUpdate = new Button();
            btnAdd = new Button();
            txtWarning = new TextBox();
            txtUnit = new TextBox();
            txtQuantity = new TextBox();
            txtName = new TextBox();
            txtId = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            btnCheck = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStorage).BeginInit();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvStorage);
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(4, 0);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1166, 902);
            panel1.TabIndex = 0;
            // 
            // dgvStorage
            // 
            dgvStorage.AllowUserToAddRows = false;
            dgvStorage.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvStorage.BackgroundColor = SystemColors.ButtonHighlight;
            dgvStorage.BorderStyle = BorderStyle.None;
            dgvStorage.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvStorage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStorage.Location = new Point(8, 111);
            dgvStorage.Margin = new Padding(3, 4, 3, 4);
            dgvStorage.Name = "dgvStorage";
            dgvStorage.RowHeadersVisible = false;
            dgvStorage.RowHeadersWidth = 51;
            dgvStorage.RowTemplate.Height = 24;
            dgvStorage.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStorage.Size = new Size(685, 780);
            dgvStorage.TabIndex = 3;
            dgvStorage.CellClick += dgvStorage_CellContentClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnCheck);
            panel2.Controls.Add(btnDelete);
            panel2.Controls.Add(txtSearch);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(8, 19);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(685, 85);
            panel2.TabIndex = 2;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(591, 28);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(75, 39);
            btnDelete.TabIndex = 2;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(96, 28);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(237, 27);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(13, 28);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "TÌm kiếm";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnUpdate);
            panel3.Controls.Add(btnAdd);
            panel3.Controls.Add(txtWarning);
            panel3.Controls.Add(txtUnit);
            panel3.Controls.Add(txtQuantity);
            panel3.Controls.Add(txtName);
            panel3.Controls.Add(txtId);
            panel3.Controls.Add(label6);
            panel3.Controls.Add(label5);
            panel3.Controls.Add(label4);
            panel3.Controls.Add(label3);
            panel3.Controls.Add(label2);
            panel3.Location = new Point(699, 15);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(457, 882);
            panel3.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(265, 419);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(172, 45);
            btnUpdate.TabIndex = 16;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(38, 419);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(193, 45);
            btnAdd.TabIndex = 15;
            btnAdd.Text = "Thêm ";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtWarning
            // 
            txtWarning.BorderStyle = BorderStyle.None;
            txtWarning.Location = new Point(265, 329);
            txtWarning.Name = "txtWarning";
            txtWarning.Size = new Size(172, 20);
            txtWarning.TabIndex = 14;
            // 
            // txtUnit
            // 
            txtUnit.BorderStyle = BorderStyle.None;
            txtUnit.Location = new Point(265, 260);
            txtUnit.Name = "txtUnit";
            txtUnit.Size = new Size(172, 20);
            txtUnit.TabIndex = 13;
            // 
            // txtQuantity
            // 
            txtQuantity.BorderStyle = BorderStyle.None;
            txtQuantity.Location = new Point(265, 191);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.Size = new Size(172, 20);
            txtQuantity.TabIndex = 12;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(265, 124);
            txtName.Name = "txtName";
            txtName.Size = new Size(172, 20);
            txtName.TabIndex = 11;
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.None;
            txtId.Location = new Point(265, 61);
            txtId.Name = "txtId";
            txtId.Size = new Size(172, 20);
            txtId.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label6.Location = new Point(42, 329);
            label6.Name = "label6";
            label6.Size = new Size(114, 20);
            label6.TabIndex = 4;
            label6.Text = "Mức cảnh báo";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(42, 260);
            label5.Name = "label5";
            label5.Size = new Size(56, 20);
            label5.TabIndex = 3;
            label5.Text = "Đơn vị";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(42, 191);
            label4.Name = "label4";
            label4.Size = new Size(74, 20);
            label4.TabIndex = 2;
            label4.Text = "Số lượng";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(37, 124);
            label3.Name = "label3";
            label3.Size = new Size(126, 20);
            label3.TabIndex = 1;
            label3.Text = "Tên nguyên liệu";
            label3.Click += label3_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(37, 50);
            label2.Name = "label2";
            label2.Size = new Size(32, 20);
            label2.TabIndex = 0;
            label2.Text = "Mã";
            // 
            // btnCheck
            // 
            btnCheck.Location = new Point(451, 28);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(94, 39);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "Kiểm tra ";
            btnCheck.UseVisualStyleBackColor = true;
            btnCheck.Click += btnCheck_Click;
            // 
            // AdminStorageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1172, 906);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminStorageForm";
            Text = "AdminStorageForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvStorage).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.DataGridView dgvStorage;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private TextBox txtName;
        private TextBox txtId;
        private TextBox txtQuantity;
        private TextBox txtUnit;
        private TextBox txtWarning;
        private Button btnUpdate;
        private Button btnAdd;
        private Button btnCheck;
    }
}