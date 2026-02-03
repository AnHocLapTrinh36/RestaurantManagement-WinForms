using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class DiningTableRepository:IDiningTableRepository
    {
        private readonly AppDbContext _context;
        public DiningTableRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<DiningTable>> GetAllAsync()
        {
            return await _context.DiningTables.ToListAsync();
        }

        public async Task<DiningTable?> GetByIdAsync(int id)
        {
            return await _context.DiningTables
                .SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<bool> ExistsByNameAsync(string tableName)
        {
            return await _context.DiningTables
                .AnyAsync(x => x.TableName == tableName);
        }

        public async Task AddAsync(DiningTable table)
        {
            await _context.DiningTables.AddAsync(table);
        }

        public async Task DeleteAsync(DiningTable table)
        {
            _context.DiningTables.Remove(table);
            await Task.CompletedTask;
        }

        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
