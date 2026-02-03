using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Interfaces
{
    public  interface IDashboardRepository
    {
        Task<int> CountActiveTableAsync();
        Task<int> CountOpenInvoicesAsync();
        Task<int> CountTodayInvoicesAsync();
        Task<decimal> GetTodayRevenueAsync();
        Task<decimal> GetCurrentMonthRevenueAsync();
    }
}
