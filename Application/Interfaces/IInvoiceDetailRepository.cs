using Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public  interface IInvoiceDetailRepository
    {
        Task<InvoiceDetail?> GetDetailAsync(int id);
        Task<Invoice?> GetInvoiceAsync(int invoiceId);
        Task<Food?> GetFoodAsync(int foodId);

        Task<List<InvoiceDetail>> GetByStatusAsync(int status);
        Task<List<InvoiceDetail>> GetHistoryAsync();

        Task AddAsync(InvoiceDetail detail);
        Task RemoveAsync(InvoiceDetail detail);

        Task <int> SaveChangesAsync();
    }
}
