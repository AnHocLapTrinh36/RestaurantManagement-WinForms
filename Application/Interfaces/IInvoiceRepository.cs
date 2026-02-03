using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public interface IInvoiceRepository
    {
        Task<List<Invoice>> GetAllAsync();
        Task<Invoice?> GetByIdAsync(int id);

        Task<DiningTable?> GetTableByIdAsync(int tableId);

        Task<List<Invoice>> GetUnpaidByTableAsync(int tableId);
        Task<List<Invoice>> SearchByDateAsync(DateTime from, DateTime to);

        Task AddInvoiceAsync(Invoice invoice);
        Task AddInvoiceDetailAsync(InvoiceDetail detail);
        Task RemoveInvoiceAsync(Invoice invoice);

        Task<int> SaveChangesAsync();
    }
}
