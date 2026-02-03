using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class AttendanceService
    {
        private readonly IAttendanceRepository _attendanceRepo;
        private readonly IEmployeeRepository _employeeRepo;
    
    public AttendanceService(
            IAttendanceRepository attendanceRepo,
            IEmployeeRepository employeeRepo)
        {
            _attendanceRepo = attendanceRepo;
            _employeeRepo = employeeRepo;
        }
        public async Task<List<Attendance>> GetAll()
        {
            return await _attendanceRepo.GetAllAsync();
        }
        public async Task<ServiceResult> AddOrUpdate(
               int employeeId, DateOnly workDate, decimal workHours)
        {
            if (workHours <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "So gio lam phai lon hon 0"
                };

            var emp = await _employeeRepo.GetByIdAsync(employeeId);
            if (emp == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Nhan vien khong ton tai"
                };

            var exist = await _attendanceRepo
                .GetByEmployeeAndDateAsync(employeeId, workDate);

            if (exist != null)
            {
                exist.HoursWorked = (double)workHours;
                await _attendanceRepo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Da cap nhat thanh cong"
                };
            }

            try
            {
                var att = new Attendance
                {
                    EmployeeId = employeeId,
                    WorkDate = workDate,
                    HoursWorked = (double)workHours
                };

                await _attendanceRepo.AddAsync(att);
                await _attendanceRepo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Nhap gio lam viec thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi nhap gio lam viec " + ex.Message
                };
            }
        }

        // Update
        public async Task<ServiceResult> Update(int id, double hoursWorked)
        {
            if (hoursWorked <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "So gio lam phai lon hon 0"
                };

            var att = await _attendanceRepo.GetByIdAsync(id);
            if (att == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Khong tim thay du lieu cham cong"
                };

            att.HoursWorked = hoursWorked;
            await _attendanceRepo.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Cap nhat gio lam viec thanh cong"
            };
        }

        // Delete
        public async Task<ServiceResult> Delete(int id)
        {
            var att = await _attendanceRepo.GetByIdAsync(id);
            if (att == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Khong tim thay du lieu can xoa"
                };

            await _attendanceRepo.RemoveAsync(att);
            await _attendanceRepo.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Xoa cham cong thanh cong"
            };
        }
    }
}
