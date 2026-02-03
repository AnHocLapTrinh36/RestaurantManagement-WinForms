
using Application.Services;
using Domain.Entities;
using DTO;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace ui3.AdminForm
{
    public partial class AdminChangePass : Form
    {
 
        private readonly AuthService _authService;
        public AdminChangePass(AuthService authService)
        {
            InitializeComponent();
            _authService = authService;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            string phone = AppSession.CurrentUser.Phone;
            string pass = txtPass.Text.Trim();
            string newPass = txtNewPass.Text.Trim();
            var result =await _authService.ChangePass(phone, pass, newPass);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                AppSession.CurrentUser =(Employee) result.Data;
                this.Close(); }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
