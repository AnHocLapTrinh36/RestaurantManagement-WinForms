
using Application.Services;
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
    public partial class AdminDashboard : Form
    {
        private readonly DashboardService _dashboardService;
        public AdminDashboard(DashboardService dashboardService)
        {
            InitializeComponent();
            _dashboardService = dashboardService;
            LoadDashboard();
        }
        private async Task  LoadDashboard()
        {
            txtTable.Text=(await _dashboardService.CountActiveTable()).ToString();
            txtInvoice.Text=(await _dashboardService.CountOpenInvoices()).ToString();
            txtInvoiceToday.Text=(await _dashboardService.CountTodayInvoices()).ToString();
            decimal revenue= await _dashboardService.GetTodayRevenue();
            txtRevenue.Text=revenue.ToString("N0")+"VND";
           decimal revenueMoth= await _dashboardService.GetCurrentMonthRevenue();
            txtRevenueMonth.Text = revenueMoth.ToString("N0") + "VND";
        }
    }
}
