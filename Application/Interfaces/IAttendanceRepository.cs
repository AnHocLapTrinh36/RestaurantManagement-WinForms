using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public  interface IAttendanceRepository
    {
        Task<List<Attendance>> GetAllAsync();

        Task<Attendance?> GetByEmployeeAndDateAsync(int employeeId, DateOnly workDate);

        Task<Attendance?> GetByIdAsync(int id);

        Task AddAsync(Attendance attendance);

        Task RemoveAsync(Attendance attendance);

        Task SaveChangesAsync();
    }
}
