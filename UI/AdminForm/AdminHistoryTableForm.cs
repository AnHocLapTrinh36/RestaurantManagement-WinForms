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
    public partial class AdminHistoryTableForm : Form
    {
      
        private readonly InvoiceDetailService _detailService;
        public AdminHistoryTableForm(InvoiceDetailService invoiceDetailService)
        {
            InitializeComponent();
     
            _detailService = invoiceDetailService;
            //LoadHistory();
            this.Load += AdminHistoryTableForm_Load;
        }
        private async void AdminHistoryTableForm_Load(object sender, EventArgs e)
        {
            await LoadHistory();
        }
        private async Task LoadHistory()
        {
            dgvListOrderItem.DataSource = null;
            dgvListOrderItem.DataSource = await _detailService.GetHistory(null, null);
        }

        private async void btnFilter_Click(object sender, EventArgs e)
        {
            string foodName = txtSearchFood.Text.Trim();
            DateTime? date = dateOrder.Value;
            dgvListOrderItem.DataSource = null;
            dgvListOrderItem.DataSource=await _detailService.GetHistory(foodName, date);
        }
    }
}
