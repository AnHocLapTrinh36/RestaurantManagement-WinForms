using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class FoodRepository:IFoodRepository
    {
        private readonly AppDbContext _context;

        public FoodRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Food>> GetAllAsync()
        {
            return await _context.Foods.ToListAsync();
        }

        public async Task<Food?> GetByIdAsync(int id)
        {
            return await _context.Foods
                .SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string foodName)
        {
            return await _context.Foods
                .AnyAsync(x => x.FoodName == foodName);
        }

        public async Task AddAsync(Food food)
        {
            await _context.Foods.AddAsync(food);
        }

        public void Remove(Food food)
        {
            _context.Foods.Remove(food);
        }

        public async Task<List<Food>> SearchByNameAsync(string keyword)
        {
            return await _context.Foods
                .Where(f => f.FoodName.Contains(keyword))
                .ToListAsync();
        }

        public async Task<List<Food>> SortByPriceAsync(bool ascending)
        {
            return ascending
                ? await _context.Foods.OrderBy(f => f.Price).ToListAsync()
                : await _context.Foods.OrderByDescending(f => f.Price).ToListAsync();
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
