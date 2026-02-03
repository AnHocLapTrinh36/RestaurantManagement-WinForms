namespace ui3.AdminForm
{
    partial class TimeKeepingForm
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
            panel4 = new Panel();
            txtPhone = new TextBox();
            txtName = new TextBox();
            label4 = new Label();
            label3 = new Label();
            nudTime = new NumericUpDown();
            label2 = new Label();
            panel3 = new Panel();
            dgvTimeKeeping = new DataGridView();
            panel2 = new Panel();
            btnSave = new Button();
            dtTimeKeeping = new DateTimePicker();
            label1 = new Label();
            panel1.SuspendLayout();
            panel4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudTime).BeginInit();
            panel3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTimeKeeping).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(panel4);
            panel1.Controls.Add(panel3);
            panel1.Controls.Add(panel2);
            panel1.Location = new Point(4, 2);
            panel1.Margin = new Padding(3, 4, 3, 4);
            panel1.Name = "panel1";
            panel1.Size = new Size(1153, 900);
            panel1.TabIndex = 0;
            // 
            // panel4
            // 
            panel4.Controls.Add(txtPhone);
            panel4.Controls.Add(txtName);
            panel4.Controls.Add(label4);
            panel4.Controls.Add(label3);
            panel4.Controls.Add(nudTime);
            panel4.Controls.Add(label2);
            panel4.Location = new Point(771, 136);
            panel4.Name = "panel4";
            panel4.Size = new Size(379, 760);
            panel4.TabIndex = 2;
            panel4.Paint += panel4_Paint;
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Location = new Point(179, 140);
            txtPhone.Name = "txtPhone";
            txtPhone.ReadOnly = true;
            txtPhone.Size = new Size(197, 20);
            txtPhone.TabIndex = 5;
            // 
            // txtName
            // 
            txtName.BorderStyle = BorderStyle.None;
            txtName.Location = new Point(179, 77);
            txtName.Name = "txtName";
            txtName.ReadOnly = true;
            txtName.Size = new Size(197, 20);
            txtName.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label4.Location = new Point(3, 138);
            label4.Name = "label4";
            label4.Size = new Size(111, 23);
            label4.TabIndex = 3;
            label4.Text = "Số điện thoại";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label3.Location = new Point(3, 78);
            label3.Name = "label3";
            label3.Size = new Size(36, 23);
            label3.TabIndex = 2;
            label3.Text = "Tên";
            // 
            // nudTime
            // 
            nudTime.Location = new Point(226, 189);
            nudTime.Name = "nudTime";
            nudTime.Size = new Size(150, 27);
            nudTime.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label2.Location = new Point(3, 189);
            label2.Name = "label2";
            label2.Size = new Size(203, 23);
            label2.TabIndex = 0;
            label2.Text = "Thời gian làm trong ngày";
            label2.Click += label2_Click;
            // 
            // panel3
            // 
            panel3.Controls.Add(dgvTimeKeeping);
            panel3.Location = new Point(9, 132);
            panel3.Margin = new Padding(3, 4, 3, 4);
            panel3.Name = "panel3";
            panel3.Size = new Size(756, 764);
            panel3.TabIndex = 1;
            // 
            // dgvTimeKeeping
            // 
            dgvTimeKeeping.AllowUserToAddRows = false;
            dgvTimeKeeping.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTimeKeeping.BackgroundColor = SystemColors.ButtonHighlight;
            dgvTimeKeeping.BorderStyle = BorderStyle.None;
            dgvTimeKeeping.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvTimeKeeping.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTimeKeeping.Location = new Point(3, 4);
            dgvTimeKeeping.Margin = new Padding(3, 4, 3, 4);
            dgvTimeKeeping.Name = "dgvTimeKeeping";
            dgvTimeKeeping.RowHeadersVisible = false;
            dgvTimeKeeping.RowHeadersWidth = 51;
            dgvTimeKeeping.RowTemplate.Height = 24;
            dgvTimeKeeping.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTimeKeeping.Size = new Size(741, 756);
            dgvTimeKeeping.TabIndex = 5;
            dgvTimeKeeping.CellClick += dgvTimeKeeping_CellContentClick;
            // 
            // panel2
            // 
            panel2.Controls.Add(btnSave);
            panel2.Controls.Add(dtTimeKeeping);
            panel2.Controls.Add(label1);
            panel2.Location = new Point(9, 14);
            panel2.Margin = new Padding(3, 4, 3, 4);
            panel2.Name = "panel2";
            panel2.Size = new Size(1141, 111);
            panel2.TabIndex = 0;
            // 
            // btnSave
            // 
            btnSave.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnSave.Location = new Point(1012, 36);
            btnSave.Margin = new Padding(3, 4, 3, 4);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(96, 40);
            btnSave.TabIndex = 2;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // dtTimeKeeping
            // 
            dtTimeKeeping.Location = new Point(221, 36);
            dtTimeKeeping.Margin = new Padding(3, 4, 3, 4);
            dtTimeKeeping.Name = "dtTimeKeeping";
            dtTimeKeeping.Size = new Size(252, 27);
            dtTimeKeeping.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Microsoft Sans Serif", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(13, 36);
            label1.Name = "label1";
            label1.Size = new Size(181, 20);
            label1.TabIndex = 0;
            label1.Text = "Bảng chấm công tháng";
            // 
            // TimeKeepingForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1169, 918);
            Controls.Add(panel1);
            Margin = new Padding(3, 4, 3, 4);
            Name = "TimeKeepingForm";
            Text = "TimeKeepingForm";
            panel1.ResumeLayout(false);
            panel4.ResumeLayout(false);
            panel4.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudTime).EndInit();
            panel3.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvTimeKeeping).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Panel panel3;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.DateTimePicker dtTimeKeeping;
        private System.Windows.Forms.DataGridView dgvTimeKeeping;
        private Panel panel4;
        private Label label2;
        private NumericUpDown nudTime;
        private TextBox txtPhone;
        private TextBox txtName;
        private Label label4;
        private Label label3;
    }
}