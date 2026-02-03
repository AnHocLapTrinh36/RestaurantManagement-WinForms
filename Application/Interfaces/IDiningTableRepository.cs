using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IDiningTableRepository
    {
        Task<List<DiningTable>> GetAllAsync();

        Task<DiningTable?> GetByIdAsync(int id);

        Task<bool> ExistsByNameAsync(string tableName);

        Task AddAsync(DiningTable table);

        Task DeleteAsync(DiningTable table);

        Task SaveChangesAsync();
    }
}
