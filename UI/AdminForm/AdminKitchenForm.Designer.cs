namespace ui3.AdminForm
{
    partial class AdminKitchenForm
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
            panel5 = new Panel();
            btnPerformed = new Button();
            panel2 = new Panel();
            dgvService = new DataGridView();
            panel6 = new Panel();
            btnServiced = new Button();
            panel4 = new Panel();
            label2 = new Label();
            panel1 = new Panel();
            dgvDish = new DataGridView();
            panel3 = new Panel();
            label1 = new Label();
            btnCancel = new Button();
            panel5.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvService).BeginInit();
            panel6.SuspendLayout();
            panel4.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDish).BeginInit();
            panel3.SuspendLayout();
            SuspendLayout();
            // 
            // panel5
            // 
            panel5.Controls.Add(btnCancel);
            panel5.Controls.Add(btnPerformed);
            panel5.Location = new Point(11, 782);
            panel5.Margin = new Padding(3, 4, 3, 4);
            panel5.Name = "panel5";
            panel5.Size = new Size(552, 110);
            panel5.TabIndex = 5;
            // 
            // btnPerformed
            // 
            btnPerformed.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnPerformed.Location = new Point(7, 24);
            btnPerformed.Margin = new Padding(3, 4, 3, 4);
            btnPerformed.Name = "btnPerformed";
            btnPerformed.Size = new Size(253, 62);
            btnPerformed.TabIndex = 0;
            btnPerformed.Text = "Đã thực hiện xong";
            btnPerformed.UseVisualStyleBackColor = true;
            // 
            // panel2
            // 
            panel2.Controls.Add(dgvService);
            panel2.Controls.Add(panel6);
            panel2.Controls.Add(panel4);
            panel2.Location = new Point(581, 15);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(478, 879);
            panel2.TabIndex = 4;
            // 
            // dgvService
            // 
            dgvService.AllowUserToAddRows = false;
            dgvService.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvService.BackgroundColor = SystemColors.ButtonHighlight;
            dgvService.BorderStyle = BorderStyle.None;
            dgvService.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvService.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvService.Location = new Point(3, 85);
            dgvService.Margin = new Padding(3, 4, 3, 4);
            dgvService.Name = "dgvService";
            dgvService.RowHeadersVisible = false;
            dgvService.RowHeadersWidth = 51;
            dgvService.RowTemplate.Height = 24;
            dgvService.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvService.Size = new Size(468, 678);
            dgvService.TabIndex = 3;
            dgvService.CellContentClick += dgvService_CellContentClick;
            // 
            // panel6
            // 
            panel6.Controls.Add(btnServiced);
            panel6.Location = new Point(6, 770);
            panel6.Margin = new Padding(3, 4, 3, 4);
            panel6.Name = "panel6";
            panel6.Size = new Size(468, 106);
            panel6.TabIndex = 2;
            // 
            // btnServiced
            // 
            btnServiced.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnServiced.Location = new Point(6, 21);
            btnServiced.Margin = new Padding(3, 4, 3, 4);
            btnServiced.Name = "btnServiced";
            btnServiced.Size = new Size(459, 62);
            btnServiced.TabIndex = 0;
            btnServiced.Text = "Đã phục vụ cho khách";
            btnServiced.UseVisualStyleBackColor = true;
            btnServiced.Click += btnServiced_Click_1;
            // 
            // panel4
            // 
            panel4.Controls.Add(label2);
            panel4.Location = new Point(3, 12);
            panel4.Margin = new Padding(3, 4, 3, 4);
            panel4.Name = "panel4";
            panel4.Size = new Size(472, 61);
            panel4.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(23, 11);
            label2.Name = "label2";
            label2.Size = new Size(222, 20);
            label2.TabIndex = 0;
            label2.Text = "Danh sách món cần phục vụ";
            // 
            // panel1
            // 
            panel1.Controls.Add(dgvDish);
            panel1.Controls.Add(panel3);
            panel1.Location = new Point(12, 15);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(563, 879);
            panel1.TabIndex = 3;
            // 
            // dgvDish
            // 
            dgvDish.AllowUserToAddRows = false;
            dgvDish.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvDish.BackgroundColor = SystemColors.ButtonHighlight;
            dgvDish.BorderStyle = BorderStyle.None;
            dgvDish.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvDish.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvDish.Location = new Point(6, 82);
            dgvDish.Margin = new Padding(3, 4, 3, 4);
            dgvDish.Name = "dgvDish";
            dgvDish.RowHeadersVisible = false;
            dgvDish.RowHeadersWidth = 51;
            dgvDish.RowTemplate.Height = 24;
            dgvDish.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvDish.Size = new Size(542, 678);
            dgvDish.TabIndex = 1;
            // 
            // panel3
            // 
            panel3.Controls.Add(label1);
            panel3.Location = new Point(6, 12);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(546, 61);
            panel3.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(21, 11);
            label1.Name = "label1";
            label1.Size = new Size(232, 20);
            label1.TabIndex = 0;
            label1.Text = "Danh sách món cần thực hiện";
            // 
            // btnCancel
            // 
            btnCancel.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnCancel.Location = new Point(287, 24);
            btnCancel.Margin = new Padding(3, 4, 3, 4);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(253, 62);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Hủy ";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // AdminKitchenForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 911);
            Controls.Add(panel5);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminKitchenForm";
            Text = "AdminKitchenForm";
            panel5.ResumeLayout(false);
            panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvService).EndInit();
            panel6.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvDish).EndInit();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel5;
        private System.Windows.Forms.Button btnPerformed;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.DataGridView dgvService;
        private System.Windows.Forms.Panel panel6;
        private System.Windows.Forms.Button btnServiced;
        private System.Windows.Forms.Panel panel4;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.DataGridView dgvDish;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Label label1;
        private Button btnCancel;
    }
}