using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public  interface IEmployeeRepository
    {
        Task<List<Employee>> GetAllAsync();

        Task<Employee?> GetByIdAsync(int id);

        Task<bool> ExistsByPhone_UpdateAsync(string phone,int id);

        Task<bool> ExistsByPhoneAsync(string phone);
        Task AddAsync(Employee employee);

        Task RemoveAsync(Employee employee);

        Task SaveChangesAsync();
    }
}
