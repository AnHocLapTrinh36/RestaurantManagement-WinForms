using Application.Interfaces;
using DTO;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;

namespace Application.Services
{
    public  class AuthService
    {
        private readonly IAuthRepository _authRepo;

        public AuthService(IAuthRepository authRepo)
        {
            _authRepo = authRepo;
        }
        private string HashPassword(string password)
        {
            using var sha = SHA256.Create();
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
        public async Task<ServiceResult> Login(string phone, string password)
        {
            if (string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(password))
                return new ServiceResult { Success = false, Message = "Vui lòng nhập đầy đủ thông tin" };

            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
                return new ServiceResult { Success = false, Message = "Số điện thoại không hợp lệ" };

            var user = await _authRepo.GetByPhoneAsync(phone);
            if (user == null)
                return new ServiceResult { Success = false, Message = "Sai số điện thoại" };

            string hashed = HashPassword(password);
            if (user.Password != hashed)
                return new ServiceResult { Success = false, Message = "Sai mật khẩu" };

            return new ServiceResult
            {
                Success = true,
                Message = "Thành công",
                Data = user
            };
        }
        public async Task<ServiceResult> ChangePass(
            string phone,
            string password,
            string newPassword)
        {
            if (string.IsNullOrWhiteSpace(phone)
                || string.IsNullOrWhiteSpace(password)
                || string.IsNullOrWhiteSpace(newPassword))
                return new ServiceResult { Success = false, Message = "Vui lòng nhập đầy đủ thông tin" };

            if (!Regex.IsMatch(phone, @"^0\d{9}$"))
                return new ServiceResult { Success = false, Message = "Số điện thoại không hợp lệ" };

            var emp = await _authRepo.GetByPhoneAsync(phone);
            if (emp == null)
                return new ServiceResult { Success = false, Message = "Sai số điện thoại" };

            string hashed = HashPassword(password);
            if (emp.Password != hashed)
                return new ServiceResult { Success = false, Message = "Sai mật khẩu" };

            if (newPassword.Length < 6)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Mật khẩu ít nhất 6 kí tự"
                };

            emp.Password = HashPassword(newPassword);

            try
            {
                await _authRepo.SaveChangesAsync();
                return new ServiceResult
                {
                    Success = true,
                    Message = "Thành công",
                    Data = emp
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Lỗi khi đổi mật khẩu " + ex.Message
                };
            }
        }
    }
}
