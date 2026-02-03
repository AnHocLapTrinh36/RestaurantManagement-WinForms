using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class FoodIngredientService
    {
        private readonly IFoodIngredientRepository _repo;

        public FoodIngredientService(IFoodIngredientRepository repo)
        {
            _repo = repo;
        }

        // lay tat ca nguyen lieu cua mon
        public async Task<List<FoodIngredient>> GetByFoodId(int foodId)
        {
            return await _repo.GetByFoodIdAsync(foodId);
        }

        // them nguyen lieu vao mon an
        public async Task<ServiceResult> AddIngredientToFood(
            int foodId, int ingredientId, decimal quantity)
        {
            if (quantity <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "So luong phai lon hon 0"
                };

            if (!await _repo.FoodExistsAsync(foodId))
                return new ServiceResult { Success = false, Message = "Mon an khong ton tai" };

            if (!await _repo.IngredientExistsAsync(ingredientId))
                return new ServiceResult { Success = false, Message = "Nguyen lieu khong ton tai" };

            var existing = await _repo.GetAsync(foodId, ingredientId);
            if (existing != null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Nguyen lieu da co trong mon an"
                };

            try
            {
                var foodIng = new FoodIngredient
                {
                    FoodId = foodId,
                    IngredientId = ingredientId,
                    QuantityUsed = quantity
                };

                await _repo.AddAsync(foodIng);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Them nguyen lieu vao cong thuc thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi them nguyen lieu vao cong thuc" + ex.Message
                };
            }
        }

        // cap nhat so luong
        public async Task<ServiceResult> UpdateQuantity(
            int foodId, int ingredientId, decimal quantity)
        {
            if (quantity <= 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "So luong phai lon hon 0"
                };

            var existing = await _repo.GetAsync(foodId, ingredientId);
            if (existing == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Nguyen lieu chua ton tai trong cong thu"
                };

            try
            {
                existing.QuantityUsed = quantity;
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Cap nhat so luong nguyen lieu thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi cap nhat" + ex.Message
                };
            }
        }

        // xoa nguyen lieu khoi cong thuc
        public async Task<ServiceResult> RemoveIngredientFromFood(
            int foodId, int ingredientId)
        {
            var existing = await _repo.GetAsync(foodId, ingredientId);
            if (existing == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Nguyen lieu khong ton tai trong cong thu"
                };

            try
            {
                _repo.Remove(existing);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Xoa nguyen lieu khoi mon an thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi xoa" + ex.Message
                };
            }
        }
    }
}
