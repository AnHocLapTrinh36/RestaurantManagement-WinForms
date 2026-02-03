namespace ui3.AdminForm
{
    partial class AdminChangePass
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
            btnCancel = new Button();
            btnSave = new Button();
            txtNewPass = new TextBox();
            txtPass = new TextBox();
            txtPhone = new TextBox();
            NewPass = new Label();
            pass = new Label();
            phone = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Controls.Add(btnCancel);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(txtNewPass);
            panel1.Controls.Add(txtPass);
            panel1.Controls.Add(txtPhone);
            panel1.Controls.Add(NewPass);
            panel1.Controls.Add(pass);
            panel1.Controls.Add(phone);
            panel1.Location = new Point(11, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(448, 267);
            panel1.TabIndex = 0;
            // 
            // btnCancel
            // 
            btnCancel.Location = new Point(311, 198);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(103, 36);
            btnCancel.TabIndex = 6;
            btnCancel.Text = "Hủy";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(188, 198);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(97, 36);
            btnSave.TabIndex = 1;
            btnSave.Text = "Lưu";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // txtNewPass
            // 
            txtNewPass.BorderStyle = BorderStyle.None;
            txtNewPass.Location = new Point(188, 154);
            txtNewPass.Name = "txtNewPass";
            txtNewPass.Size = new Size(226, 20);
            txtNewPass.TabIndex = 5;
            txtNewPass.UseSystemPasswordChar = true;
            // 
            // txtPass
            // 
            txtPass.BorderStyle = BorderStyle.None;
            txtPass.Location = new Point(188, 99);
            txtPass.Name = "txtPass";
            txtPass.Size = new Size(226, 20);
            txtPass.TabIndex = 4;
            txtPass.UseSystemPasswordChar = true;
            // 
            // txtPhone
            // 
            txtPhone.BorderStyle = BorderStyle.None;
            txtPhone.Location = new Point(188, 44);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(226, 20);
            txtPhone.TabIndex = 3;
            // 
            // NewPass
            // 
            NewPass.AutoSize = true;
            NewPass.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            NewPass.Location = new Point(37, 151);
            NewPass.Name = "NewPass";
            NewPass.Size = new Size(116, 23);
            NewPass.TabIndex = 2;
            NewPass.Text = "Mật khẩu mới";
            // 
            // pass
            // 
            pass.AutoSize = true;
            pass.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            pass.Location = new Point(37, 99);
            pass.Name = "pass";
            pass.Size = new Size(82, 23);
            pass.TabIndex = 1;
            pass.Text = "Mật khẩu";
            // 
            // phone
            // 
            phone.AutoSize = true;
            phone.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 163);
            phone.Location = new Point(37, 45);
            phone.Name = "phone";
            phone.Size = new Size(116, 23);
            phone.TabIndex = 0;
            phone.Text = "Số điện thoại ";
            // 
            // AdminChangePass
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(485, 291);
            Controls.Add(panel1);
            Name = "AdminChangePass";
            Text = "Đổi mật khẩu";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label NewPass;
        private Label pass;
        private Label phone;
        private TextBox txtNewPass;
        private TextBox txtPass;
        private TextBox txtPhone;
        private Button btnCancel;
        private Button btnSave;
    }
}