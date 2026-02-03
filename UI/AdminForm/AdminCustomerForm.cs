using Application.Services;

using Domain.Entities;
using Microsoft.Extensions.DependencyInjection;
using Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.TrackBar;

namespace ui3.AdminForm
{
    public partial class AdminCustomerForm : Form
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly EmployeeService _employeeService;
        private List<Employee> _employees;
        private Employee _selectEmployee;
        public AdminCustomerForm(EmployeeService employeeService, IServiceProvider serviceProvider)
        {
            InitializeComponent();
            _employeeService = employeeService;
            SetInitialUI();
            LoadEmployeeList();
            _serviceProvider = serviceProvider;
        }
        private void SetInitialUI()
        {
            _selectEmployee = null;
            btnDelete.Visible = false;
            //btnTimeKeeping.Visible = false;
            btnUpdate.Visible = false;
            btnSave.Visible = false;
            btnAdd.Visible = true;
            txtId.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtRole.Clear();
            txtSalary.Clear();
            txtPass.Clear();
            txtId.ReadOnly = true;
        }
        public async Task LoadEmployeeList()
        {
            _employees =await _employeeService.GetAll();
            dgvCustomer.DataSource = null;
            dgvCustomer.DataSource = _employees;
            dgvCustomer.Columns["FullName"].HeaderText = "Tên nhân viên ";
            dgvCustomer.Columns["Role"].HeaderText = "Chức vụ";
            dgvCustomer.Columns["Phone"].HeaderText = "Số điện thoại";
            //an cac cot khong muon hien thi
            dgvCustomer.Columns["Id"].Visible = false;
            dgvCustomer.Columns["Attendances"].Visible = false;
            dgvCustomer.Columns["Password"].Visible = false;
            dgvCustomer.Columns["Invoices"].Visible = false;
            dgvCustomer.Columns["HourlyRate"].Visible = false;
            txtId.ReadOnly = true;
        }

        private void dgvCustomer_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            //lay Employee dang duoc chon
            _selectEmployee = _employees[e.RowIndex];
            //hien thi thong tin 
            txtId.Text = _selectEmployee.Id.ToString();
            txtName.Text = _selectEmployee.FullName.ToString();
            txtPhone.Text = _selectEmployee.Phone.ToString();
            txtRole.Text = _selectEmployee.Role.ToString();
            txtSalary.Text = _selectEmployee.HourlyRate.ToString();
            txtPass.Text = "";//khong hien thi mat khau
            btnDelete.Visible = true;
            btnTimeKeeping.Visible = true;
            btnUpdate.Visible = true;
            btnAdd.Visible = true;
            btnSave.Visible = false;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            _selectEmployee = null;
            txtId.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtRole.Clear();
            txtSalary.Clear();
            txtPass.Clear();
            btnDelete.Visible = false;
            btnUpdate.Visible = false;
            btnAdd.Visible = false;
            btnSave.Visible = true;
            btnTimeKeeping.Visible = false;
            txtName.Focus();
        }

        private async void btnUpdate_Click(object sender, EventArgs e)
        {
            if (_selectEmployee == null)
            {
                MessageBox.Show("Chon nhan vien truoc khi cap nhat");
                return;
            }
            // ta validate luong vi so nhap text thay vi number

            decimal salary;
            bool ok = decimal.TryParse(txtSalary.Text, out salary);
            if (!ok || salary <= 0)
            {
                MessageBox.Show("Luong khong hop le");
                return;
            }
            _selectEmployee.FullName = txtName.Text;
            _selectEmployee.Phone = txtPhone.Text;
            _selectEmployee.Role = txtRole.Text;
            _selectEmployee.HourlyRate = salary;
            //validate pass vi co nhap mat khau thi moi cap nhat mat khau
            if (!string.IsNullOrWhiteSpace(txtPass.Text))
                _selectEmployee.Password = txtPass.Text;
            var result =await _employeeService.Update(_selectEmployee);
            if (result.Success)
            {
                MessageBox.Show(result.Message);
                LoadEmployeeList();
                SetInitialUI();
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            decimal salary;
            bool ok = decimal.TryParse(txtSalary.Text, out salary);
            if (!ok || salary <= 0)
            {
                MessageBox.Show("Luong khong hop le");
                return;
            }
            var emp = new Employee
            {
                FullName = txtName.Text,
                Phone = txtPhone.Text,
                Role = txtRole.Text,
                HourlyRate = salary,
                Password = txtPass.Text,
            };
            var result = await _employeeService.Add(emp);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadEmployeeList();
                SetInitialUI();
            }
        }

        private async void btnDelete_Click(object sender, EventArgs e)
        {
            if (_selectEmployee == null)
            {
                MessageBox.Show("Vui long chon nhan vien can xoa");
                return;
            }
            var confirm = MessageBox.Show(
                "Ban co chac muon xoa", "Xac nhan",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
                );
            if (confirm == DialogResult.No) return;
            var result = await _employeeService.Delete(_selectEmployee.Id);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                LoadEmployeeList();
                SetInitialUI();
            }
        }
        //Trong WinForms, khi bạn gán một danh sách mới vào DataSource của DataGridView(dgv), các cột vẫn giữ nguyên cấu trúc(HeaderText, Visible, Width...) là nhờ vào cơ chế tự động khớp dữ liệu theo tên thuộc tính và sự tồn tại của thuộc tính AutoGenerateColumns.
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            string keyword = txtSearch.Text.Trim().ToLower();
            List<Employee> result = new List<Employee>();
            foreach (var i in _employees)
            {
                if (i.FullName.ToLower().Contains(keyword))
                    result.Add(i);
            }
            dgvCustomer.DataSource = result;
        }
        //ý tôi là tại sao lại giải phóng form con
        //Vì Form con chỉ tồn tại để phục vụ một thao tác tạm thời, nên sau khi người dùng đóng nó, ta không còn nhu cầu giữ nó trong bộ nhớ nữa.
        private void btnTimeKeeping_Click(object sender, EventArgs e)
        {
            //using (TimeKeepingForm  frm = new TimeKeepingForm())
            //{
            //    frm.ShowDialog();
            //}
            var frm = _serviceProvider.GetRequiredService<TimeKeepingForm>();
            frm.ShowDialog();
        }
    }
}
