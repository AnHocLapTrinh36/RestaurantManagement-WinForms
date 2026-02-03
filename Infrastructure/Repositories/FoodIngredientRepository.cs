using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class FoodIngredientRepository:IFoodIngredientRepository
    {
        private readonly AppDbContext _context;

        public FoodIngredientRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<FoodIngredient>> GetByFoodIdAsync(int foodId)
        {
            return await _context.FoodIngredients
                .Include(fi => fi.Ingredient)
                .Include(fi => fi.Food)
                .Where(fi => fi.FoodId == foodId)
                .ToListAsync();
        }

        public async Task<FoodIngredient?> GetAsync(int foodId, int ingredientId)
        {
            return await _context.FoodIngredients
                .SingleOrDefaultAsync(fi =>
                    fi.FoodId == foodId &&
                    fi.IngredientId == ingredientId);
        }

        public async Task<bool> FoodExistsAsync(int foodId)
        {
            return await _context.Foods.AnyAsync(f => f.Id == foodId);
        }

        public async Task<bool> IngredientExistsAsync(int ingredientId)
        {
            return await _context.Ingredients.AnyAsync(i => i.Id == ingredientId);
        }

        public async Task AddAsync(FoodIngredient foodIngredient)
        {
            await _context.FoodIngredients.AddAsync(foodIngredient);
        }

        public void Remove(FoodIngredient foodIngredient)
        {
            _context.FoodIngredients.Remove(foodIngredient);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
