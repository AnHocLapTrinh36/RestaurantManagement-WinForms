
using Application.Services;
using Domain.Entities;
using DTO;
using Microsoft.Extensions.DependencyInjection;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ui3.AdminForm;

namespace ui3
{
    public partial class LoginForm : Form
    {
        private readonly AuthService _authService;
        private readonly IServiceProvider _serviceProvider;
        public LoginForm(AuthService auth, IServiceProvider serviceProvide)
        {
            InitializeComponent();
            _authService = auth;
            _serviceProvider = serviceProvide;
        }
        private void btnExit_Click(object sender, EventArgs e)
        {
            //Gửi tín hiệu “đóng” tới tất cả các Form đang mở
            System.Windows.Forms.Application.Exit();
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (MessageBox.Show("Bạn có thật sự muốn thoát", "Thông báo ", MessageBoxButtons.OKCancel) != System.Windows.Forms.DialogResult.OK)
            {
                //neu true thi se khong thuc hien su kien dong form
                e.Cancel = true;
            }
        }

        //private void btnLogin_Click(object sender, EventArgs e)
        //{

        //    AdminMainFom m = new AdminMainFom();
        //    // tam an form login
        //    this.Hide();
        //    //showDialog la khi form m dong thi moới thao tác với form cha(login) được 
        //    m.ShowDialog();
        //    this.Show();
        //}

        private async void btnLogin_Click(object sender, EventArgs e)
        {
            string phone = txtPhone.Text.Trim();
            string password = txbPassword.Text.Trim();
            if (string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu ");
                return;
            }
            AuthService authService = _authService;
            var result = await authService.Login(phone, password);
            if (!result.Success)
            {
                MessageBox.Show(result.Message);
                return;
            }
            var user = (Employee)result.Data;//user dang nhap thanh cong
            AppSession.CurrentUser = user;
            this.Hide();
            Form nextForm;
            if (user.Role == "Admin")
            {
                //nextForm = new AdminMainFom();
                nextForm = _serviceProvider.GetRequiredService<AdminMainFom>();
            }
            else
            {
                //nextForm=new MainForm();
                nextForm = _serviceProvider.GetRequiredService<MainForm>();
            }
            nextForm.ShowDialog();
            this.Show();
        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
