namespace ui3.AdminForm
{
    partial class AdminMenuForm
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
            dgvListFood = new DataGridView();
            panel5 = new Panel();
            btnDeleteFood = new Button();
            btnAddFood = new Button();
            txtFindFood = new TextBox();
            label1 = new Label();
            panel2 = new Panel();
            panel4 = new Panel();
            btnIngredient = new Button();
            chkIsAvailable = new CheckBox();
            txtPrice = new TextBox();
            txtName = new TextBox();
            txtId = new TextBox();
            btnAdd = new Button();
            label4 = new Label();
            label3 = new Label();
            btnUpdateChange = new Button();
            btnClearChange = new Button();
            label2 = new Label();
            te = new Label();
            panel3 = new Panel();
            btnAddImage = new Button();
            pictureBox1 = new PictureBox();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvListFood).BeginInit();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            panel4.SuspendLayout();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvListFood);
            panel1.Controls.Add(panel5);
            panel1.Location = new Point(4, 8);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1029, 895);
            panel1.TabIndex = 0;
            // 
            // dgvListFood
            // 
            dgvListFood.AllowUserToAddRows = false;
            dgvListFood.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvListFood.BackgroundColor = SystemColors.ButtonHighlight;
            dgvListFood.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvListFood.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvListFood.Location = new Point(11, 117);
            dgvListFood.Margin = new Padding(3, 4, 3, 4);
            dgvListFood.Name = "dgvListFood";
            dgvListFood.RowHeadersVisible = false;
            dgvListFood.RowHeadersWidth = 51;
            dgvListFood.RowTemplate.Height = 24;
            dgvListFood.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvListFood.Size = new Size(1012, 722);
            dgvListFood.TabIndex = 1;
            dgvListFood.CellClick += dgvListFood_CellContentClick;
            // 
            // panel5
            // 
            panel5.Controls.Add(btnDeleteFood);
            panel5.Controls.Add(btnAddFood);
            panel5.Controls.Add(txtFindFood);
            panel5.Controls.Add(label1);
            panel5.Location = new Point(8, 11);
            panel5.Margin = new Padding(3, 4, 3, 4);
            panel5.Name = "panel5";
            panel5.Size = new Size(1015, 98);
            panel5.TabIndex = 0;
            // 
            // btnDeleteFood
            // 
            btnDeleteFood.Location = new Point(484, 15);
            btnDeleteFood.Margin = new Padding(3, 4, 3, 4);
            btnDeleteFood.Name = "btnDeleteFood";
            btnDeleteFood.Size = new Size(90, 52);
            btnDeleteFood.TabIndex = 3;
            btnDeleteFood.Text = "Xóa món";
            btnDeleteFood.UseVisualStyleBackColor = true;
            btnDeleteFood.Click += btnDeleteFood_Click;
            // 
            // btnAddFood
            // 
            btnAddFood.Location = new Point(370, 15);
            btnAddFood.Margin = new Padding(3, 4, 3, 4);
            btnAddFood.Name = "btnAddFood";
            btnAddFood.Size = new Size(90, 52);
            btnAddFood.TabIndex = 2;
            btnAddFood.Text = "Thêm món";
            btnAddFood.UseVisualStyleBackColor = true;
            btnAddFood.Click += btnAddFood_Click;
            // 
            // txtFindFood
            // 
            txtFindFood.Location = new Point(166, 28);
            txtFindFood.Margin = new Padding(3, 4, 3, 4);
            txtFindFood.Name = "txtFindFood";
            txtFindFood.Size = new Size(198, 27);
            txtFindFood.TabIndex = 1;
            txtFindFood.TextChanged += txtFindFood_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(3, 28);
            label1.Name = "label1";
            label1.Size = new Size(137, 20);
            label1.TabIndex = 0;
            label1.Text = "Tìm kiếm món ăn";
            label1.Click += label1_Click_1;
            // 
            // panel2
            // 
            panel2.Controls.Add(panel4);
            panel2.Controls.Add(panel3);
            panel2.Location = new Point(1033, 8);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(717, 895);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // panel4
            // 
            panel4.Controls.Add(btnIngredient);
            panel4.Controls.Add(chkIsAvailable);
            panel4.Controls.Add(txtPrice);
            panel4.Controls.Add(txtName);
            panel4.Controls.Add(txtId);
            panel4.Controls.Add(btnAdd);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(btnUpdateChange);
            panel4.Controls.Add(btnClearChange);
            panel4.Controls.Add(label2);
            panel4.Controls.Add(te);
            panel4.Location = new Point(6, 366);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(531, 480);
            panel4.TabIndex = 1;
            panel4.Paint += panel4_Paint;
            // 
            // btnIngredient
            // 
            btnIngredient.Location = new Point(268, 209);
            btnIngredient.Margin = new Padding(3, 4, 3, 4);
            btnIngredient.Name = "btnIngredient";
            btnIngredient.Size = new Size(257, 62);
            btnIngredient.TabIndex = 17;
            btnIngredient.Text = "Công thức";
            btnIngredient.UseVisualStyleBackColor = true;
            btnIngredient.Click += btnIngredient_Click;
            // 
            // chkIsAvailable
            // 
            chkIsAvailable.AutoSize = true;
            chkIsAvailable.Location = new Point(386, 70);
            chkIsAvailable.Name = "chkIsAvailable";
            chkIsAvailable.Size = new Size(86, 24);
            chkIsAvailable.TabIndex = 16;
            chkIsAvailable.Text = "Còn bán";
            chkIsAvailable.UseVisualStyleBackColor = true;
            // 
            // txtPrice
            // 
            txtPrice.BorderStyle = BorderStyle.None;
            txtPrice.Location = new Point(131, 167);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(249, 20);
            txtPrice.TabIndex = 15;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(131, 120);
            txtName.Name = "txtName";
            txtName.Size = new Size(249, 20);
            txtName.TabIndex = 14;
            // 
            // txtId
            // 
            txtId.BorderStyle = BorderStyle.None;
            txtId.Location = new Point(131, 74);
            txtId.Name = "txtId";
            txtId.Size = new Size(249, 20);
            txtId.TabIndex = 13;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(3, 209);
            btnAdd.Margin = new Padding(3, 4, 3, 4);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(259, 62);
            btnAdd.TabIndex = 12;
            btnAdd.Text = "Thêm";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(30, 75);
            label4.Name = "label4";
            label4.Size = new Size(69, 20);
            label4.TabIndex = 10;
            label4.Text = "Mã món";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.Window;
            label3.ForeColor = Color.Red;
            label3.ImageAlign = ContentAlignment.TopLeft;
            label3.Location = new Point(27, 19);
            label3.Name = "label3";
            label3.Size = new Size(471, 20);
            label3.TabIndex = 9;
            label3.Text = "Lưu ý: Thực hiện hiện theo thức tự thêm món -> thêm loại nguyên liệu";
            label3.Click += label3_Click;
            // 
            // btnUpdateChange
            // 
            btnUpdateChange.Location = new Point(266, 306);
            btnUpdateChange.Margin = new Padding(3, 4, 3, 4);
            btnUpdateChange.Name = "btnUpdateChange";
            btnUpdateChange.Size = new Size(259, 62);
            btnUpdateChange.TabIndex = 5;
            btnUpdateChange.Text = "Cập nhật";
            btnUpdateChange.UseVisualStyleBackColor = true;
            btnUpdateChange.Click += btnUpdateChange_Click;
            // 
            // btnClearChange
            // 
            btnClearChange.Location = new Point(3, 306);
            btnClearChange.Margin = new Padding(3, 4, 3, 4);
            btnClearChange.Name = "btnClearChange";
            btnClearChange.Size = new Size(259, 62);
            btnClearChange.TabIndex = 4;
            btnClearChange.Text = "Hủy bỏ thay đổi";
            btnClearChange.UseVisualStyleBackColor = true;
            btnClearChange.Click += btnClearChange_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(27, 174);
            label2.Name = "label2";
            label2.Size = new Size(35, 20);
            label2.TabIndex = 2;
            label2.Text = "Giá";
            // 
            // te
            // 
            te.AutoSize = true;
            te.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            te.Location = new Point(26, 120);
            te.Name = "te";
            te.Size = new Size(74, 20);
            te.TabIndex = 1;
            te.Text = "Tên món";
            // 
            // panel3
            // 
            panel3.Controls.Add(btnAddImage);
            panel3.Controls.Add(pictureBox1);
            panel3.Location = new Point(5, 4);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(534, 355);
            panel3.TabIndex = 0;
            // 
            // btnAddImage
            // 
            btnAddImage.Location = new Point(231, 276);
            btnAddImage.Margin = new Padding(3, 4, 3, 4);
            btnAddImage.Name = "btnAddImage";
            btnAddImage.Size = new Size(75, 29);
            btnAddImage.TabIndex = 1;
            btnAddImage.Text = "Ảnh";
            btnAddImage.UseVisualStyleBackColor = true;
            btnAddImage.Click += btnAddImage_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new Point(127, 45);
            pictureBox1.Margin = new Padding(3, 4, 3, 4);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(272, 175);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1762, 911);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminMenuForm";
            Text = "AdminMenuForm";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvListFood).EndInit();
            panel5.ResumeLayout(false);
            panel5.PerformLayout();
            panel2.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddFood;
        private System.Windows.Forms.TextBox txtFindFood;
        private System.Windows.Forms.DataGridView dgvListFood;
        private System.Windows.Forms.Button btnDeleteFood;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label te;
        private System.Windows.Forms.Button btnAddImage;
        private System.Windows.Forms.Button btnUpdateChange;
        private System.Windows.Forms.Button btnClearChange;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private Button btnAdd;
        private TextBox txtId;
        private TextBox txtPrice;
        private TextBox txtName;
        private CheckBox chkIsAvailable;
        private Button btnIngredient;
    }
}