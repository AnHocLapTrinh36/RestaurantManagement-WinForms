using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class FoodService
    {
        private readonly IFoodRepository _repo;

        public FoodService(IFoodRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Food>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Food?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ServiceResult> Add(Food food)
        {
            if (food == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Du lieu mon an khong hop le"
                };

            if (string.IsNullOrWhiteSpace(food.FoodName))
                return new ServiceResult
                {
                    Success = false,
                    Message = "ten mon khong duoc de trong"
                };

            if (await _repo.ExistsByNameAsync(food.FoodName))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Món này đã được tạo"
                };

            if (food.Price <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Gia mon an phai lon hon 0"
                };

            try
            {
                await _repo.AddAsync(food);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Them mon an thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "da xay ra loi khi them mon an " + ex.Message
                };
            }
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var f = await _repo.GetByIdAsync(id);
            if (f == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Khong tim thay mon an can xoa"
                };

            try
            {
                _repo.Remove(f);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Xoa mon an thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Da xay ra loi khi xoa mon an: " + ex.Message
                };
            }
        }

        public async Task<ServiceResult> Update(Food food)
        {
            if (food == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Du lieu mon an khong hop le"
                };

            var existing = await _repo.GetByIdAsync(food.Id);
            if (existing == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Khong tim thay mon an can sua"
                };

            if (string.IsNullOrWhiteSpace(food.FoodName))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Ten mon khong duoc de trong"
                };

            if (food.Price <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Gia mon an phai lon hon 0"
                };

            try
            {
                existing.FoodName = food.FoodName;
                existing.Price = food.Price;
                existing.IsAvailable = food.IsAvailable;

                if (!string.IsNullOrEmpty(food.ImagePath))
                    existing.ImagePath = food.ImagePath;

                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Cap nhat mon an thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Da xay ra loi khi cap nhat mon an " + ex.Message
                };
            }
        }

        public async Task<List<Food>> SearchByName(string keyword)
        {
            return await _repo.SearchByNameAsync(keyword);
        }

        public async Task<List<Food>> SortByPrice(bool ascending = true)
        {
            return await _repo.SortByPriceAsync(ascending);
        }
    }
}
