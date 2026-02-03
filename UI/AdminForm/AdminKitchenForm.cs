
using Application.Services;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ui3.AdminForm
{
    public partial class AdminKitchenForm : Form
    {
        //khai bao 

        private readonly InvoiceDetailService _detailService;
        public AdminKitchenForm(InvoiceDetailService invoiceDetailService)
        {
            InitializeComponent();
            _detailService = invoiceDetailService;
            //LoadDish();
            //LoadService();
            this.Load += KitchenForm_Load;
            btnPerformed.Click += BtnPerformed_Click;
            btnServiced.Click += BtnServiced_Click;
        }
        private async void KitchenForm_Load(object sender, EventArgs e)
        {
            await LoadDish();
            await LoadService();
        }
        //mon dang cho che bien (status =0)
        private async Task LoadDish()
        {
            dgvDish.DataSource =await _detailService.GetWaitingDishes();
        }
        private async Task LoadService()
        {
            dgvService.DataSource =await _detailService.GetServedWatingDishes();
        }
        private async void BtnPerformed_Click(object sender, EventArgs e)
        {
            if (dgvDish.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn món cần chế biến xong ");
                return;
            }
            int id = (int)dgvDish.SelectedRows[0].Cells["Id"].Value;
            var result =await _detailService.ChangeStatus(id, 1);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                await LoadDish();
                await LoadService();
            }
        }
        private async void BtnServiced_Click(object sender, EventArgs e)
        {
            if (dgvService.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn món đã phục vụ");
                return;
            }
            int id = (int)dgvService.SelectedRows[0].Cells["Id"].Value;
            var result =await _detailService.ChangeStatus(id, 2);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
              await  LoadDish();
                await  LoadService();
            }
        }

        private void dgvService_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnServiced_Click_1(object sender, EventArgs e)
        {

        }

        private async void btnCancel_Click(object sender, EventArgs e)
        {

            if (dgvDish.SelectedRows.Count == 0)
            {
                MessageBox.Show("Chọn món cần hủy ");
                return;
            }
            int id = (int)dgvDish.SelectedRows[0].Cells["Id"].Value;
            var result =await _detailService.ChangeStatus(id, 3);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                await   LoadDish();
                await  LoadService();
            }
        }
    }
}
