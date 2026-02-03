using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class IngredientService
    {
        private readonly IIngredientRepository _repo;

        public IngredientService(IIngredientRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Ingredient>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<ServiceResult> Add(Ingredient ing)
        {
            if (string.IsNullOrWhiteSpace(ing.IngredientName))
                return new ServiceResult { Success = false, Message = "Da xay ra loi khi them loai nguyen lieu" };

            if (await _repo.ExistsByNameAsync(ing.IngredientName))
                return new ServiceResult { Success = false, Message = "Nguyên liệu này đã tồn tại " };

            await _repo.AddAsync(ing);
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Them loai nguyen lieu thanh cong" };
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var ing = await _repo.GetByIdAsync(id);
            if (ing == null)
                return new ServiceResult { Success = false, Message = "khong tim thay nguyen lieu can xoa" };

            _repo.Remove(ing);
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Xoa nguyen lieu thanh cong" };
        }

        public async Task<ServiceResult> Update(Ingredient ing)
        {
            if (ing == null)
                return new ServiceResult { Success = false, Message = "Du lieu khong hop le" };

            var existing = await _repo.GetByIdAsync(ing.Id);
            if (existing == null)
                return new ServiceResult { Success = false, Message = "Khong tim thay nguyen lieu can sua" };

            if (string.IsNullOrWhiteSpace(ing.IngredientName))
                return new ServiceResult { Success = false, Message = "Ten nguyen lieu khong duoc de trong" };

            existing.Unit = ing.Unit;
            existing.Quantity = ing.Quantity;
            existing.MinQuantity = ing.MinQuantity;
            existing.IngredientName = ing.IngredientName;

            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Cap nhat thanh cong" };
        }

        public async Task<ServiceResult> ImportStock(int id, decimal amount)
        {
            if (amount <= 0)
                return new ServiceResult { Success = false, Message = "nguyen lieu nhap phai lon hon 0" };

            var ing = await _repo.GetByIdAsync(id);
            if (ing == null)
                return new ServiceResult { Success = false, Message = " Nguyen lieu khong ton tai" };

            ing.Quantity += amount;
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Nhap kho thanh cong" };
        }

        public async Task<ServiceResult> UseIngredient(int id, decimal amount)
        {
            var ing = await _repo.GetByIdAsync(id);
            if (ing == null)
                return new ServiceResult { Success = false, Message = " Khong tim thay nguyen lieu can su dung" };

            if (ing.Quantity < amount)
                return new ServiceResult { Success = false, Message = "Khong du nguyen lieu" };

            ing.Quantity -= amount;
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "ok" };
        }

        public async Task<ServiceResult> CheckQuantityIngredient()
        {
            var list = await _repo.GetLowQuantityAsync(3);

            if (list.Count == 0)
                return new ServiceResult { Success = false, Message = "Không có nguyên liệu nào sắp hết " };

            return new ServiceResult { Success = true, Data = list };
        }
    }
}
