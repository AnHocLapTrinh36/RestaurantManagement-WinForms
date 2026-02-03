using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class AttendanceRepository :IAttendanceRepository
    {
        private readonly AppDbContext _context;
        public AttendanceRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<Attendance>> GetAllAsync()
        {
            return await _context.Attendances
                .Include(x => x.Employee)
                .ToListAsync();
        }
        public async Task<Attendance?> GetByIdAsync(int id)
        {
            return await _context.Attendances
                .SingleOrDefaultAsync(x => x.Id == id);
        }
        public async Task<Attendance?> GetByEmployeeAndDateAsync(
           int employeeId, DateOnly workDate)
        {
            return await _context.Attendances
                .SingleOrDefaultAsync(x =>
                    x.EmployeeId == employeeId &&
                    x.WorkDate == workDate);
        }
        public async Task AddAsync(Attendance attendance)
        {
            await _context.Attendances.AddAsync(attendance);
        }
        public async Task RemoveAsync(Attendance attendance)
        {
            _context.Attendances.Remove(attendance);
            await Task.CompletedTask;
        }
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}
