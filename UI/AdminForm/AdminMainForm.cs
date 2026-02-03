using Application.Services;
using DTO;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ui3.AdminForm;

namespace ui3.AdminForm
{
    public partial class AdminMainFom : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly FoodService _foodService;
        private readonly DiningTableService diningTableService;
        private readonly InvoiceService _invoiceService;
        private readonly InvoiceDetailService _invoiceDetailService;
        private readonly IngredientService _ingredientService;
        private readonly EmployeeService _employeeService;
        private readonly AuthService _authService;
        private readonly DashboardService _dashboardService;
        private Form currentFormChild;
        public AdminMainFom(IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _serviceProvider = serviceProvider;

        }

        private void OpenChildForm(Form childForm)
        {
            //neu currentFormChild da khoi tao thi đóng  no lai
            if (currentFormChild != null)
            {
                currentFormChild.Close();
                currentFormChild.Dispose();
                currentFormChild = null;
            }
            currentFormChild = childForm;
            //childForm.TopLevel = false; nghĩa là form này không phải là form cấp cao nhất(top - level window) nữa, mà sẽ được coi như một control con bên trong form cha.
            childForm.TopLevel = false;
            //4:42 đây chỉ là css tăt cai khung
            childForm.FormBorderStyle = FormBorderStyle.None;
            //-Form con sẽ chiếm toàn bộ diện tích của container(ở đây là panelBody).
            childForm.Dock = DockStyle.Fill;
            //-Thêm form con vào danh sách control con của panelBody, để nó hiển thị bên trong panel.
            panelBody.Controls.Add(childForm);
            //-Gán form con vào thuộc tính Tag của panel.Tag là một property kiểu object dùng để lưu dữ liệu tùy ý(ở đây lưu tham chiếu đến form con).
            panelBody.Tag = childForm;
            //-Đưa form con lên trước cùng trong panel, đảm bảo nó không bị che bởi các control khác.
            childForm.BringToFront();
            //Hiển thị form con(render ra giao diện).
            childForm.Show();
        }
     
        //form menu
        private void btnMenu_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AdminMenuForm>();
            OpenChildForm(form);
            label1.Text = btnMenu.Text;
        }

        private void btnTable_Click(object sender, EventArgs e)
        {
            //var form = _serviceProvider.GetService<AdminTableForm>();
            //OpenChildForm(form);
            //label1.Text = btnTable.Text;
        }

        private void btnKitchen_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AdminKitchenForm>();
            OpenChildForm(form);
            label1.Text = btnKitchen.Text;
        }

        private void btnHistoryTable_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AdminHistoryTableForm>();
            OpenChildForm(form);
            label1.Text = btnHistoryTable.Text;
        }

        private void btnStorage_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AdminStorageForm>();
            OpenChildForm(form);
            label1.Text = btnStorage.Text;
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetRequiredService<AdminCustomerForm>();
            OpenChildForm(form);
            label1.Text = btnCustomer.Text;
        }

        private void btnTable_Click_1(object sender, EventArgs e)
        {
            var form = _serviceProvider.GetService<AdminTableForm>();
            OpenChildForm(form);
            label1.Text = btnTable.Text;
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            //this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void logoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void ChangePassToolStripMenuItem_Click(object sender, EventArgs e)
        {
            //using (AdminChangePass adminChangePass = new AdminChangePass())
            //{
            //    adminChangePass.ShowDialog();
            //}
            var form = _serviceProvider.GetRequiredService<AdminChangePass>();
            form.ShowDialog();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            //OpenChildForm(new AdminDashboard());
            //label1.Text = btnDashboard.Text;
            var form = _serviceProvider.GetRequiredService<AdminDashboard>();
            OpenChildForm(form);
            label1.Text = btnDashboard.Text;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {

        }
    }
}
