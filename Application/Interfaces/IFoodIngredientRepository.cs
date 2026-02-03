using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IFoodIngredientRepository
    {
        Task<List<FoodIngredient>> GetByFoodIdAsync(int foodId);

        Task<FoodIngredient?> GetAsync(int foodId, int ingredientId);

        Task<bool> FoodExistsAsync(int foodId);

        Task<bool> IngredientExistsAsync(int ingredientId);

        Task AddAsync(FoodIngredient foodIngredient);

        void Remove(FoodIngredient foodIngredient);

        Task<int> SaveChangesAsync();
    }
}
