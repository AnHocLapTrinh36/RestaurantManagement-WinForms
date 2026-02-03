using Application.Interfaces;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class DashboardRepository:IDashboardRepository
    {
        private readonly AppDbContext _context;

        public DashboardRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<int> CountActiveTableAsync()
        {
            return await _context.DiningTables
                .CountAsync(x => x.IsActive == false);
        }
        public async Task<int> CountOpenInvoicesAsync()
        {
            return await _context.Invoices
                .CountAsync(i => i.Status == 0);
        }

        public async Task<int> CountTodayInvoicesAsync()
        {
            var today = DateTime.Today;
            return await _context.Invoices
                .CountAsync(i => i.CreatedDate.Date == today);
        }
        public async Task<decimal> GetTodayRevenueAsync()
        {
            var today = DateTime.Today;
            return await _context.Invoices
                .Where(i => i.CreatedDate.Date == today && i.Status == 1)
                .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;
        }

        public async Task<decimal> GetCurrentMonthRevenueAsync()
        {
            var month = DateTime.Today.Month;
            var year = DateTime.Today.Year;

            return await _context.Invoices
                .Where(i => i.CreatedDate.Month == month && i.CreatedDate.Year == year)
                .SumAsync(i => (decimal?)i.TotalAmount) ?? 0;
        }
    }
}
