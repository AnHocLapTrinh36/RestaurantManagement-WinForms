using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IIngredientRepository
    {
        Task<List<Ingredient>> GetAllAsync();

        Task<bool> ExistsByNameAsync(string name);

        Task<Ingredient?> GetByIdAsync(int id);

        Task AddAsync(Ingredient ingredient);

        void Remove(Ingredient ingredient);

        Task<int> SaveChangesAsync();

        Task<List<Ingredient>> GetLowQuantityAsync(decimal threshold);
    }
}
