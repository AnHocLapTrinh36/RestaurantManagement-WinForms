using Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public  class DashboardService
    {
        private readonly IDashboardRepository _dashboardRepository;
        public DashboardService(IDashboardRepository dashboardRepository)
        {
            _dashboardRepository = dashboardRepository;
        }

        public Task<int> CountActiveTable()
            => _dashboardRepository.CountActiveTableAsync();

        public Task<int> CountOpenInvoices()
            => _dashboardRepository.CountOpenInvoicesAsync();

        public Task<int> CountTodayInvoices()
            => _dashboardRepository.CountTodayInvoicesAsync();

        public Task<decimal> GetTodayRevenue()
            => _dashboardRepository.GetTodayRevenueAsync();

        public Task<decimal> GetCurrentMonthRevenue()
            => _dashboardRepository.GetCurrentMonthRevenueAsync();
    }
}
