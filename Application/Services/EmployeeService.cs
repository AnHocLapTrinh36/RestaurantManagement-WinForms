using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public  class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepo;

        public EmployeeService(IEmployeeRepository employeeRepo)
        {
            _employeeRepo = employeeRepo;
        }

        public async Task<List<Employee>> GetAll()
        {
            return await _employeeRepo.GetAllAsync();
        }

        // ===== Hash password (giữ nguyên logic cũ) =====
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(password);
            var hash = sha.ComputeHash(bytes);
            return Convert.ToBase64String(hash);
        }

        public async Task<ServiceResult> Add(Employee emp)
        {
            if (string.IsNullOrWhiteSpace(emp.FullName))
                return new ServiceResult { Success = false, Message = "Ten nhan vien khong duoc de trong" };

            if (string.IsNullOrWhiteSpace(emp.Phone))
                return new ServiceResult { Success = false, Message = "So dien thoai khong duoc de trong" };

            if (!Regex.IsMatch(emp.Phone, @"^0\d{9}$"))
                return new ServiceResult { Success = false, Message = "Số điện thoại không hợp lệ" };

            if (await _employeeRepo.ExistsByPhoneAsync(emp.Phone))
                return new ServiceResult { Success = false, Message = "Số điện thoại bị trùng" };

            if (emp.HourlyRate <= 0)
                return new ServiceResult { Success = false, Message = "Luong phai lon hon 0" };

            if (string.IsNullOrWhiteSpace(emp.Role))
                return new ServiceResult { Success = false, Message = "Role khong duoc de trong" };

            if (string.IsNullOrWhiteSpace(emp.Password))
                return new ServiceResult { Success = false, Message = "Mat khau khong duoc de trong" };

            if (emp.Password.Length < 6)
                return new ServiceResult { Success = false, Message = "Mat khau it nhat 6 ki tu" };

            try
            {
                emp.Password = HashPassword(emp.Password);
                await _employeeRepo.AddAsync(emp);
                await _employeeRepo.SaveChangesAsync();

                return new ServiceResult { Success = true, Message = "Them nhan vien thanh cong" };
            }
            catch (Exception ex)
            {
                return new ServiceResult { Success = false, Message = "Da xay ra loi " + ex.Message };
            }
        }

        public async Task<ServiceResult> Update(Employee emp)
        {
            var existing = await _employeeRepo.GetByIdAsync(emp.Id);
            if (existing == null)
                return new ServiceResult { Success = false, Message = "Khong tim thay nhan vien can sua" };

            if (string.IsNullOrWhiteSpace(emp.FullName))
                return new ServiceResult { Success = false, Message = "Ten nhan vien khong duoc de trong" };

            if (string.IsNullOrWhiteSpace(emp.Phone))
                return new ServiceResult { Success = false, Message = "So dien thoai khong duoc de trong" };

            if (!Regex.IsMatch(emp.Phone, @"^0\d{9}$"))
                return new ServiceResult { Success = false, Message = "Số điện thoại không hợp lệ" };

            if (await _employeeRepo.ExistsByPhone_UpdateAsync(emp.Phone,emp.Id))
                return new ServiceResult { Success = false, Message = "Số điện thoại bị trùng" };

            if (emp.HourlyRate <= 0)
                return new ServiceResult { Success = false, Message = "Luong phai lon hon 0" };

            if (string.IsNullOrWhiteSpace(emp.Role))
                return new ServiceResult { Success = false, Message = "Role khong duoc de trong" };

            existing.FullName = emp.FullName;
            existing.Phone = emp.Phone;
            existing.Role = emp.Role;
            existing.HourlyRate = emp.HourlyRate;

            if (!string.IsNullOrWhiteSpace(emp.Password))
            {
                if (emp.Password.Length < 6)
                    return new ServiceResult { Success = false, Message = "Mat khau it nhat 6 ki tu" };

                existing.Password = HashPassword(emp.Password);
            }

            await _employeeRepo.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Cap nhat nhan vien thanh cong"
            };
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var emp = await _employeeRepo.GetByIdAsync(id);
            if (emp == null)
                return new ServiceResult { Success = false, Message = "Khong tim thay" };

            await _employeeRepo.RemoveAsync(emp);
            await _employeeRepo.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Xoa nhan vien thanh cong"
            };
        }
    }
}
