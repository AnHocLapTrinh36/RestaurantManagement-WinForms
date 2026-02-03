using Application.Interfaces;
using Domain.Entities;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Infrastructure.Repositories
{
    public  class InvoiceRepository:IInvoiceRepository
    {

        private readonly AppDbContext _context;

        public InvoiceRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Invoice>> GetAllAsync()
        {
            return await _context.Invoices
                .Include(x => x.Table)
                .Include(x => x.InvoiceDetails)
                    .ThenInclude(d => d.Food)
                .ToListAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _context.Invoices
                .Include(x => x.InvoiceDetails)
                .SingleOrDefaultAsync(x => x.Id == id);
        }

        public async Task<DiningTable?> GetTableByIdAsync(int tableId)
        {
            return await _context.DiningTables
                .SingleOrDefaultAsync(x => x.Id == tableId);
        }

        public async Task<List<Invoice>> GetUnpaidByTableAsync(int tableId)
        {
            return await _context.Invoices
                .Include(x => x.InvoiceDetails)
                .Where(x => x.TableId == tableId && x.Status == 0)
                .ToListAsync();
        }

        public async Task<List<Invoice>> SearchByDateAsync(DateTime from, DateTime to)
        {
            return await _context.Invoices
                .Where(x => x.CreatedDate >= from && x.CreatedDate <= to)
                .ToListAsync();
        }

        public async Task AddInvoiceAsync(Invoice invoice)
        {
            await _context.Invoices.AddAsync(invoice);
        }

        public async Task AddInvoiceDetailAsync(InvoiceDetail detail)
        {
            await _context.InvoicesDetails.AddAsync(detail);
        }

        public async Task RemoveInvoiceAsync(Invoice invoice)
        {
            _context.Invoices.Remove(invoice);
            await Task.CompletedTask;
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
