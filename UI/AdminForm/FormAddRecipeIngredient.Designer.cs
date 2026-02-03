namespace ui3.AdminForm
{
    partial class FormAddRecipeIngredient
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
            dgvIngredient = new DataGridView();
            panel3 = new Panel();
            btnAddIngridient = new Button();
            label2 = new Label();
            txtSearchIngredient = new TextBox();
            btnUpdate = new Button();
            panel2 = new Panel();
            dgvRecipe = new DataGridView();
            panel4 = new Panel();
            nudQuantity = new NumericUpDown();
            label3 = new Label();
            btnDelete = new Button();
            label1 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvIngredient).BeginInit();
            panel3.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecipe).BeginInit();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvIngredient);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(12, 15);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(561, 582);
            panel1.TabIndex = 0;
            // 
            // dgvIngredient
            // 
            dgvIngredient.AllowUserToAddRows = false;
            dgvIngredient.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvIngredient.BackgroundColor = SystemColors.ButtonHighlight;
            dgvIngredient.BorderStyle = BorderStyle.None;
            dgvIngredient.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvIngredient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvIngredient.Location = new Point(0, 110);
            dgvIngredient.Margin = new Padding(3, 4, 3, 4);
            dgvIngredient.Name = "dgvIngredient";
            dgvIngredient.RowHeadersVisible = false;
            dgvIngredient.RowHeadersWidth = 51;
            dgvIngredient.RowTemplate.Height = 24;
            dgvIngredient.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvIngredient.Size = new Size(518, 471);
            dgvIngredient.TabIndex = 2;
            dgvIngredient.CellClick += dgvIngredient_CellContentClick;
            // 
            // panel3
            // 
            panel3.Controls.Add(btnAddIngridient);
            panel3.Controls.Add(label2);
            panel3.Controls.Add(txtSearchIngredient);
            panel3.Location = new Point(10, 10);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(539, 82);
            panel3.TabIndex = 0;
            // 
            // btnAddIngridient
            // 
            btnAddIngridient.Location = new Point(361, 23);
            btnAddIngridient.Margin = new Padding(3, 4, 3, 4);
            btnAddIngridient.Name = "btnAddIngridient";
            btnAddIngridient.Size = new Size(147, 35);
            btnAddIngridient.TabIndex = 3;
            btnAddIngridient.Text = "Thêm nguyên liệu";
            btnAddIngridient.UseVisualStyleBackColor = true;
            btnAddIngridient.Click += btnAddIngridient_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 9F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(3, 26);
            label2.Name = "label2";
            label2.Size = new Size(146, 18);
            label2.TabIndex = 1;
            label2.Text = "Tìm kiếm nguyên liệu";
            // 
            // txtSearchIngredient
            // 
            txtSearchIngredient.BorderStyle = BorderStyle.None;
            txtSearchIngredient.Location = new Point(155, 30);
            txtSearchIngredient.Margin = new Padding(3, 4, 3, 4);
            txtSearchIngredient.Name = "txtSearchIngredient";
            txtSearchIngredient.Size = new Size(179, 20);
            txtSearchIngredient.TabIndex = 0;
            txtSearchIngredient.TextChanged += txtSearchIngredient_TextChanged;
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new Point(21, 44);
            btnUpdate.Margin = new Padding(3, 4, 3, 4);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(118, 29);
            btnUpdate.TabIndex = 2;
            btnUpdate.Text = "Cập nhật";
            btnUpdate.UseVisualStyleBackColor = true;
            btnUpdate.Click += btnSave_Click;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvRecipe);
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(589, 15);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(429, 582);
            panel2.TabIndex = 1;
            // 
            // dgvRecipe
            // 
            dgvRecipe.AllowUserToAddRows = false;
            dgvRecipe.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRecipe.BackgroundColor = SystemColors.ButtonHighlight;
            dgvRecipe.BorderStyle = BorderStyle.None;
            dgvRecipe.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRecipe.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvRecipe.Location = new Point(9, 110);
            dgvRecipe.Margin = new Padding(3, 4, 3, 4);
            dgvRecipe.Name = "dgvRecipe";
            dgvRecipe.RowHeadersVisible = false;
            dgvRecipe.RowHeadersWidth = 51;
            dgvRecipe.RowTemplate.Height = 24;
            dgvRecipe.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRecipe.Size = new Size(417, 469);
            dgvRecipe.TabIndex = 2;
            dgvRecipe.CellClick += dataGridView1_CellContentClick;
            // 
            // panel4
            // 
            panel4.Controls.Add(nudQuantity);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(btnDelete);
            panel4.Controls.Add(label1);
            panel4.Controls.Add(btnUpdate);
            panel4.Location = new Point(6, 4);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(420, 91);
            panel4.TabIndex = 0;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(314, 46);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(103, 27);
            nudQuantity.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(336, 13);
            label3.Name = "label3";
            label3.Size = new Size(69, 20);
            label3.TabIndex = 4;
            label3.Text = "Số lượng";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(160, 44);
            btnDelete.Margin = new Padding(3, 4, 3, 4);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(118, 29);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Xóa";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(127, 1);
            label1.Name = "label1";
            label1.Size = new Size(165, 20);
            label1.TabIndex = 0;
            label1.Text = "Nguyên liệu cần thiết";
            // 
            // FormAddRecipeIngredient
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1049, 671);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "FormAddRecipeIngredient";
            Text = "FormAddRecipeIngredient";
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvIngredient).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvRecipe).EndInit();
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.DataGridView dgvRecipe;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSearchIngredient;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnAddIngridient;
        private System.Windows.Forms.Button btnUpdate;
        private DataGridView dgvIngredient;
        private Button btnDelete;
        private NumericUpDown nudQuantity;
        private Label label3;
    }
}