using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IFoodRepository
    {
        Task<List<Food>> GetAllAsync();

        Task<Food?> GetByIdAsync(int id);

        Task<bool> ExistsByNameAsync(string foodName);

        Task AddAsync(Food food);

        void Remove(Food food);

        Task<List<Food>> SearchByNameAsync(string keyword);

        Task<List<Food>> SortByPriceAsync(bool ascending);

        Task<int> SaveChangesAsync();
    }
}
