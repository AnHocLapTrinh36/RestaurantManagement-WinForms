namespace ui3.AdminForm
{
    partial class AdminMainFom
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
            panelBody = new Panel();
            pictureBox5 = new PictureBox();
            panelTitle = new Panel();
            label1 = new Label();
            btnLogout = new Button();
            menuStrip1 = new MenuStrip();
            thêmToolStripMenuItem = new ToolStripMenuItem();
            logout = new ToolStripMenuItem();
            changePassToolStripMenuItem = new ToolStripMenuItem();
            panelMenu = new Panel();
            btnDashboard = new Button();
            btnCustomer = new Button();
            btnStorage = new Button();
            btnHistoryTable = new Button();
            btnKitchen = new Button();
            btnTable = new Button();
            btnMenu = new Button();
            panelLogo = new Panel();
            pictureBox3 = new PictureBox();
            pictureBox2 = new PictureBox();
            pictureBox1 = new PictureBox();
            pictureBox4 = new PictureBox();
            panelBody.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox5).BeginInit();
            panelTitle.SuspendLayout();
            menuStrip1.SuspendLayout();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).BeginInit();
            SuspendLayout();
            // 
            // panelBody
            // 
            panelBody.Controls.Add(pictureBox5);
            panelBody.Dock = DockStyle.Fill;
            panelBody.Location = new Point(220, 100);
            panelBody.Margin = new Padding(3, 4, 3, 4);
            panelBody.Name = "panelBody";
            panelBody.Size = new Size(1542, 820);
            panelBody.TabIndex = 5;
            // 
            // pictureBox5
            // 
            pictureBox5.Image = UI.Properties.Resources.logo;
            pictureBox5.Location = new Point(627, 327);
            pictureBox5.Name = "pictureBox5";
            pictureBox5.Size = new Size(220, 179);
            pictureBox5.TabIndex = 0;
            pictureBox5.TabStop = false;
            pictureBox5.Click += pictureBox5_Click;
            // 
            // panelTitle
            // 
            panelTitle.BackColor = Color.FromArgb(0, 150, 136);
            panelTitle.Controls.Add(label1);
            panelTitle.Controls.Add(btnLogout);
            panelTitle.Controls.Add(menuStrip1);
            panelTitle.Dock = DockStyle.Top;
            panelTitle.Location = new Point(220, 0);
            panelTitle.Margin = new Padding(3, 4, 3, 4);
            panelTitle.Name = "panelTitle";
            panelTitle.Size = new Size(1542, 100);
            panelTitle.TabIndex = 4;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top;
            label1.AutoSize = true;
            label1.FlatStyle = FlatStyle.Flat;
            label1.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            label1.Location = new Point(110, 39);
            label1.Name = "label1";
            label1.Size = new Size(64, 25);
            label1.TabIndex = 1;
            label1.Text = "Home";
            // 
            // btnLogout
            // 
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Regular, GraphicsUnit.Point, 163);
            btnLogout.ForeColor = SystemColors.Desktop;
            btnLogout.Location = new Point(1332, 29);
            btnLogout.Margin = new Padding(3, 4, 3, 4);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(150, 50);
            btnLogout.TabIndex = 0;
            btnLogout.Text = "Đăng xuất";
            btnLogout.UseVisualStyleBackColor = true;
            btnLogout.Click += btnLogout_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { thêmToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1542, 28);
            menuStrip1.TabIndex = 2;
            menuStrip1.Text = "menuStrip1";
            // 
            // thêmToolStripMenuItem
            // 
            thêmToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { logout, changePassToolStripMenuItem });
            thêmToolStripMenuItem.Name = "thêmToolStripMenuItem";
            thêmToolStripMenuItem.Size = new Size(60, 24);
            thêmToolStripMenuItem.Text = "Thêm";
            // 
            // logout
            // 
            logout.Name = "logout";
            logout.Size = new Size(181, 26);
            logout.Text = "Đăng xuât";
            logout.Click += logoutToolStripMenuItem_Click;
            // 
            // changePassToolStripMenuItem
            // 
            changePassToolStripMenuItem.Name = "changePassToolStripMenuItem";
            changePassToolStripMenuItem.Size = new Size(181, 26);
            changePassToolStripMenuItem.Text = "Đổi mật khẩu";
            changePassToolStripMenuItem.Click += ChangePassToolStripMenuItem_Click;
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(51, 51, 76);
            panelMenu.Controls.Add(btnDashboard);
            panelMenu.Controls.Add(btnCustomer);
            panelMenu.Controls.Add(btnStorage);
            panelMenu.Controls.Add(btnHistoryTable);
            panelMenu.Controls.Add(btnKitchen);
            panelMenu.Controls.Add(btnTable);
            panelMenu.Controls.Add(btnMenu);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Margin = new Padding(3, 4, 3, 4);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(220, 920);
            panelMenu.TabIndex = 3;
            // 
            // btnDashboard
            // 
            btnDashboard.Dock = DockStyle.Top;
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.ForeColor = SystemColors.GradientActiveCaption;
            btnDashboard.Location = new Point(0, 550);
            btnDashboard.Margin = new Padding(50, 62, 50, 62);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Size = new Size(220, 75);
            btnDashboard.TabIndex = 7;
            btnDashboard.Text = "Dashboard";
            btnDashboard.UseVisualStyleBackColor = true;
            btnDashboard.Click += button1_Click;
            // 
            // btnCustomer
            // 
            btnCustomer.Dock = DockStyle.Top;
            btnCustomer.FlatAppearance.BorderSize = 0;
            btnCustomer.FlatStyle = FlatStyle.Flat;
            btnCustomer.ForeColor = SystemColors.GradientActiveCaption;
            btnCustomer.Location = new Point(0, 475);
            btnCustomer.Margin = new Padding(50, 62, 50, 62);
            btnCustomer.Name = "btnCustomer";
            btnCustomer.Size = new Size(220, 75);
            btnCustomer.TabIndex = 6;
            btnCustomer.Text = "Nhân viên";
            btnCustomer.UseVisualStyleBackColor = true;
            btnCustomer.Click += btnCustomer_Click;
            // 
            // btnStorage
            // 
            btnStorage.Dock = DockStyle.Top;
            btnStorage.FlatAppearance.BorderSize = 0;
            btnStorage.FlatStyle = FlatStyle.Flat;
            btnStorage.ForeColor = SystemColors.GradientActiveCaption;
            btnStorage.Location = new Point(0, 400);
            btnStorage.Margin = new Padding(50, 62, 50, 62);
            btnStorage.Name = "btnStorage";
            btnStorage.Size = new Size(220, 75);
            btnStorage.TabIndex = 5;
            btnStorage.Text = "Kho";
            btnStorage.UseVisualStyleBackColor = true;
            btnStorage.Click += btnStorage_Click;
            // 
            // btnHistoryTable
            // 
            btnHistoryTable.Dock = DockStyle.Top;
            btnHistoryTable.FlatAppearance.BorderSize = 0;
            btnHistoryTable.FlatStyle = FlatStyle.Flat;
            btnHistoryTable.ForeColor = SystemColors.GradientActiveCaption;
            btnHistoryTable.Location = new Point(0, 325);
            btnHistoryTable.Margin = new Padding(50, 62, 50, 62);
            btnHistoryTable.Name = "btnHistoryTable";
            btnHistoryTable.Size = new Size(220, 75);
            btnHistoryTable.TabIndex = 4;
            btnHistoryTable.Text = "Lịch sử bàn";
            btnHistoryTable.UseVisualStyleBackColor = true;
            btnHistoryTable.Click += btnHistoryTable_Click;
            // 
            // btnKitchen
            // 
            btnKitchen.Dock = DockStyle.Top;
            btnKitchen.FlatAppearance.BorderSize = 0;
            btnKitchen.FlatStyle = FlatStyle.Flat;
            btnKitchen.ForeColor = SystemColors.GradientActiveCaption;
            btnKitchen.Location = new Point(0, 250);
            btnKitchen.Margin = new Padding(50, 62, 50, 62);
            btnKitchen.Name = "btnKitchen";
            btnKitchen.Size = new Size(220, 75);
            btnKitchen.TabIndex = 3;
            btnKitchen.Text = "Bếp";
            btnKitchen.UseVisualStyleBackColor = true;
            btnKitchen.Click += btnKitchen_Click;
            // 
            // btnTable
            // 
            btnTable.Dock = DockStyle.Top;
            btnTable.FlatAppearance.BorderSize = 0;
            btnTable.FlatStyle = FlatStyle.Flat;
            btnTable.ForeColor = SystemColors.GradientActiveCaption;
            btnTable.Location = new Point(0, 175);
            btnTable.Margin = new Padding(50, 62, 50, 62);
            btnTable.Name = "btnTable";
            btnTable.Size = new Size(220, 75);
            btnTable.TabIndex = 2;
            btnTable.Text = "Tình trạng bàn";
            btnTable.UseVisualStyleBackColor = true;
            btnTable.Click += btnTable_Click_1;
            // 
            // btnMenu
            // 
            btnMenu.Dock = DockStyle.Top;
            btnMenu.FlatAppearance.BorderSize = 0;
            btnMenu.FlatStyle = FlatStyle.Flat;
            btnMenu.ForeColor = SystemColors.GradientActiveCaption;
            btnMenu.Location = new Point(0, 100);
            btnMenu.Margin = new Padding(50, 62, 50, 62);
            btnMenu.Name = "btnMenu";
            btnMenu.Size = new Size(220, 75);
            btnMenu.TabIndex = 1;
            btnMenu.Text = "Menu";
            btnMenu.UseVisualStyleBackColor = true;
            btnMenu.Click += btnMenu_Click;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(39, 39, 58);
            panelLogo.Controls.Add(pictureBox4);
            panelLogo.Controls.Add(pictureBox3);
            panelLogo.Controls.Add(pictureBox2);
            panelLogo.Controls.Add(pictureBox1);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Margin = new Padding(50, 62, 50, 62);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(220, 100);
            panelLogo.TabIndex = 0;
            // 
            // pictureBox3
            // 
            pictureBox3.Dock = DockStyle.Top;
            pictureBox3.Location = new Point(0, 271);
            pictureBox3.Margin = new Padding(3, 4, 3, 4);
            pictureBox3.Name = "pictureBox3";
            pictureBox3.Size = new Size(220, 174);
            pictureBox3.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox3.TabIndex = 2;
            pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            pictureBox2.Dock = DockStyle.Top;
            pictureBox2.Location = new Point(0, 97);
            pictureBox2.Margin = new Padding(3, 4, 3, 4);
            pictureBox2.Name = "pictureBox2";
            pictureBox2.Size = new Size(220, 174);
            pictureBox2.SizeMode = PictureBoxSizeMode.AutoSize;
            pictureBox2.TabIndex = 1;
            pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            pictureBox1.Dock = DockStyle.Top;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(220, 97);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click;
            // 
            // pictureBox4
            // 
            pictureBox4.Location = new Point(3, 3);
            pictureBox4.Name = "pictureBox4";
            pictureBox4.Size = new Size(214, 97);
            pictureBox4.TabIndex = 0;
            pictureBox4.TabStop = false;
            pictureBox4.Click += pictureBox4_Click;
            // 
            // AdminMainFom
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1762, 920);
            Controls.Add(panelBody);
            Controls.Add(panelTitle);
            Controls.Add(panelMenu);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "AdminMainFom";
            Text = "AdminMenuFom";
            panelBody.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox5).EndInit();
            panelTitle.ResumeLayout(false);
            panelTitle.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            panelLogo.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox3).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox2).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)pictureBox4).EndInit();
            ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelBody;
        private System.Windows.Forms.PictureBox pictureBox5;
        private System.Windows.Forms.Panel panelTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Panel panelMenu;
        private System.Windows.Forms.Button btnHistoryTable;
        private System.Windows.Forms.Button btnKitchen;
        private System.Windows.Forms.Button btnTable;
        private System.Windows.Forms.Button btnMenu;
        private System.Windows.Forms.Panel panelLogo;
        private System.Windows.Forms.PictureBox pictureBox3;
        private System.Windows.Forms.PictureBox pictureBox2;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnCustomer;
        private System.Windows.Forms.Button btnStorage;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem thêmToolStripMenuItem;
        private ToolStripMenuItem logout;
        private ToolStripMenuItem changePassToolStripMenuItem;
        private Button btnDashboard;
        private PictureBox pictureBox4;
    }
}