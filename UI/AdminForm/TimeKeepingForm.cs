using Application.Services;
using Domain.Entities;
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
    public partial class TimeKeepingForm : Form
    {
   
        private readonly AttendanceService _attendanceService;
        private readonly EmployeeService _employeeService;
        private List<Employee> _employees;
        private List<Attendance> _attendances;
        private Attendance _selectAttendance;
        private Employee _selectEmployee;
        public TimeKeepingForm(AttendanceService attendanceService,EmployeeService employeeService)
        {
            InitializeComponent();

            _attendanceService = attendanceService;
            _employeeService = employeeService;
            LoadAttendanceList();
        }
        public async void LoadAttendanceList()
        {
            _employees =await _employeeService.GetAll();
            dgvTimeKeeping.DataSource = null;
            dgvTimeKeeping.DataSource = _employees;
            dgvTimeKeeping.Columns["FullName"].HeaderText = "Tên nhân viên ";

            dgvTimeKeeping.Columns["Phone"].HeaderText = "Số điện thoại";
            //an cac cot khong muon hien thi
            dgvTimeKeeping.Columns["Id"].Visible = false;
            dgvTimeKeeping.Columns["Attendances"].Visible = false;
            dgvTimeKeeping.Columns["Password"].Visible = false;
            dgvTimeKeeping.Columns["Invoices"].Visible = false;
            dgvTimeKeeping.Columns["HourlyRate"].Visible = false;
            dgvTimeKeeping.Columns["Role"].Visible = false;
            btnSave.Visible = false;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dgvTimeKeeping_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            //lay employee dang duoc chon
            _selectEmployee = _employees[e.RowIndex];
            txtName.Text = _selectEmployee.FullName;
            txtPhone.Text = _selectEmployee.Phone;
            btnSave.Visible = true;
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_selectEmployee == null)
            {
                MessageBox.Show("Vui lòng chọn nhân viên ");
                return;
            }
            if (nudTime.Value <= 0)
            {
                MessageBox.Show("Số giờ làm phải lớn hơn 0");
                return;
            }
            var workDate = DateOnly.FromDateTime(dtTimeKeeping.Value);
            var result=await _attendanceService.AddOrUpdate(_selectEmployee.Id, workDate,nudTime.Value);
            MessageBox.Show(result.Message);
            if (result.Success)
            {
                nudTime.Value = 0;
            }
            btnSave.Visible = false;
        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
