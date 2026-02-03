using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public class InvoiceDetailRepository : IInvoiceDetailRepository
    {
        private readonly AppDbContext _context;

        public InvoiceDetailRepository(AppDbContext context)
        {
            _context = context;
        }
        public async Task<InvoiceDetail?> GetDetailAsync(int id)
        {
            return await _context.InvoicesDetails
                .Include(x => x.Food)
                    .ThenInclude(f => f.FoodIngredients)
                        .ThenInclude(fi => fi.Ingredient)
                .Include(x => x.Invoice)
                    .ThenInclude(i => i.Table)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Invoice?> GetInvoiceAsync(int invoiceId)
        {
            return await _context.Invoices
                .FirstOrDefaultAsync(x => x.Id == invoiceId);
        }

        public async Task<Food?> GetFoodAsync(int foodId)
        {
            return await _context.Foods
                .FirstOrDefaultAsync(x => x.Id == foodId);
        }

        public async Task<List<InvoiceDetail>> GetByStatusAsync(int status)
        {
            return await _context.InvoicesDetails
                .Include(x => x.Food)
                .Include(x => x.Invoice)
                    .ThenInclude(i => i.Table)
                .Where(x => x.Status == status)
                .ToListAsync();
        }

        public async Task<List<InvoiceDetail>> GetHistoryAsync()
        {
            return await _context.InvoicesDetails
                .Include(x => x.Food)
                .Include(x => x.Invoice)
                    .ThenInclude(i => i.Table)
                .Where(x => x.Status == 2 || x.Status == 3)
                .ToListAsync();
        }

        public async Task AddAsync(InvoiceDetail detail)
        {
            await _context.InvoicesDetails.AddAsync(detail);
        }

        public async Task RemoveAsync(InvoiceDetail detail)
        {
            _context.InvoicesDetails.Remove(detail);
            await Task.CompletedTask;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
   }
