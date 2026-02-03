using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class EmployeeRepository:IEmployeeRepository
    {
        private readonly AppDbContext _context;

        public EmployeeRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Employee>> GetAllAsync()
        {
            return await _context.Employees.ToListAsync();
        }
        public async Task<Employee?> GetByIdAsync(int id)
        {
            return await _context.Employees
                .SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<bool> ExistsByPhone_UpdateAsync(string phone,int id)
        {
            return await _context.Employees
                .AnyAsync(x => x.Phone == phone&&x.Id!=id);
        }
        public async Task<bool> ExistsByPhoneAsync(string phone)
        {
            return await _context.Employees
                .AnyAsync(x => x.Phone == phone );
        }
        public async Task AddAsync(Employee employee)
        {
            await _context.Employees.AddAsync(employee);
        }
        public async Task RemoveAsync(Employee employee)
        {
            _context.Employees.Remove(employee);
            await Task.CompletedTask;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
