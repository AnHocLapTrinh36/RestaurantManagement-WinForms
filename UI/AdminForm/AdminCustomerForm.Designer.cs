namespace ui3.AdminForm
{
    partial class AdminCustomerForm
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
            dgvCustomer = new DataGridView();
            panel3 = new Panel();
            btnDelete = new Button();
            btnTimeKeeping = new Button();
            txtSearch = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            btnUpdate = new Button();
            txtPass = new TextBox();
            label7 = new Label();
            btnSave = new Button();
            btnAdd = new Button();
            txtSalary = new TextBox();
            txtRole = new TextBox();
            txtPhone = new TextBox();
            txtName = new TextBox();
            txtId = new TextBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvCustomer);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(2, 5);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(709, 899);
            panel1.TabIndex = 0;
            // 
            // dgvCustomer
            // 
            dgvCustomer.AllowUserToAddRows = false;
            dgvCustomer.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvCustomer.BackgroundColor = SystemColors.ButtonHighlight;
            dgvCustomer.BorderStyle = BorderStyle.None;
            dgvCustomer.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomer.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCustomer.Location = new Point(13, 86);
            dgvCustomer.Margin = new Padding(3, 4, 3, 4);
            dgvCustomer.Name = "dgvCustomer";
            dgvCustomer.RowHeadersVisible = false;
            dgvCustomer.RowHeadersWidth = 51;
            dgvCustomer.RowTemplate.Height = 24;
            dgvCustomer.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomer.Size = new Size(684, 809);
            dgvCustomer.TabIndex = 4;
            dgvCustomer.CellClick += dgvCustomer_CellContentClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnDelete);
            panel3.Controls.Add(btnTimeKeeping);
            panel3.Controls.Add(txtSearch);
            panel3.Controls.Add(label1);
            panel3.Location = new Point(10, 10);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(696, 69);
            panel3.TabIndex = 0;
            // 
            // btnDelete
            // 
            btnDelete.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnDelete.Location = new Point(561, 10);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(93, 46);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnTimeKeeping
            // 
            btnTimeKeeping.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnTimeKeeping.Location = new Point(435, 10);
            btnTimeKeeping.Margin = new Padding(3, 4, 3, 4);
            btnTimeKeeping.Name = "btnTimeKeeping";
            btnTimeKeeping.Size = new Size(93, 46);
            btnTimeKeeping.TabIndex = 2;
            btnTimeKeeping.Text = "Chấm công";
            btnTimeKeeping.UseVisualStyleBackColor = true;
            btnTimeKeeping.Click += btnTimeKeeping_Click;
            // 
            // txtSearch
            // 
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Location = new Point(117, 21);
            txtSearch.Margin = new Padding(3, 4, 3, 4);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(263, 20);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(34, 18);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm";
            // 
            // panel2
            // 
            panel2.Controls.Add(btnUpdate);
            panel2.Controls.Add(txtPass);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(btnAdd);
            panel2.Controls.Add(txtSalary);
            panel2.Controls.Add(txtRole);
            panel2.Controls.Add(txtPhone);
            panel2.Controls.Add(txtName);
            panel2.Controls.Add(txtId);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(717, 5);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(451, 899);
            panel2.TabIndex = 1;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(187, 472);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(94, 29);
            btnUpdate.TabIndex = 14;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // txtPass
            // 
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Location = new Point(230, 418);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(199, 20);
            txtPass.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label7.Location = new Point(67, 418);
            label7.Name = "label7";
            label7.Size = new Size(77, 20);
            label7.TabIndex = 12;
            label7.Text = "Mật khẩu";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(307, 472);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 29);
            btnSave.TabIndex = 11;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Visible = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(67, 472);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 29);
            btnAdd.TabIndex = 10;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // txtSalary
            // 
            txtSalary.BorderStyle = BorderStyle.None;
            txtSalary.Location = new Point(230, 356);
            txtSalary.Name = "txtSalary";
            txtSalary.Size = new Size(199, 20);
            txtSalary.TabIndex = 9;
            // 
            // txtRole
            // 
            txtRole.BorderStyle = BorderStyle.None;
            txtRole.Location = new Point(230, 290);
            txtRole.Name = "txtRole";
            txtRole.Size = new Size(199, 20);
            txtRole.TabIndex = 8;
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Location = new Point(230, 228);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(199, 20);
            txtPhone.TabIndex = 7;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(230, 156);
            txtName.Name = "txtName";
            txtName.Size = new Size(199, 20);
            txtName.TabIndex = 6;
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.None;
            txtId.Location = new Point(230, 86);
            txtId.Name = "txtId";
            txtId.Size = new Size(199, 20);
            txtId.TabIndex = 5;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label6.Location = new Point(67, 356);
            label6.Name = "label6";
            label6.Size = new Size(119, 20);
            label6.TabIndex = 4;
            label6.Text = "Lương theo giờ";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label5.Location = new Point(67, 290);
            label5.Name = "label5";
            label5.Size = new Size(58, 20);
            label5.TabIndex = 3;
            label5.Text = "Vai trò";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(67, 228);
            label4.Name = "label4";
            label4.Size = new Size(106, 20);
            label4.TabIndex = 2;
            label4.Text = "Số điện thoại";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(62, 156);
            label3.Name = "label3";
            label3.Size = new Size(37, 20);
            label3.TabIndex = 1;
            label3.Text = "Tên";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(62, 86);
            label2.Name = "label2";
            label2.Size = new Size(32, 20);
            label2.TabIndex = 0;
            label2.Text = "Mã";
            // 
            // AdminCustomerForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 919);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminCustomerForm";
            Text = "AdminCustomerForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvCustomer).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnTimeKeeping;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvCustomer;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private TextBox txtSalary;
        private TextBox txtRole;
        private TextBox txtPhone;
        private TextBox txtName;
        private TextBox txtId;
        private Button btnAdd;
        private Button btnSave;
        private TextBox txtPass;
        private Label label7;
        private Button btnUpdate;
    }
}