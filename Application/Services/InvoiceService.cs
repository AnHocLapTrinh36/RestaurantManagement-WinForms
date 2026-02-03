using Application.DTOs;
using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class InvoiceService
    {
        private readonly IInvoiceRepository _repo;

        public InvoiceService(IInvoiceRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<Invoice>> GetAll()
        {
            return await _repo.GetAllAsync();
        }

        public async Task<Invoice?> GetByIdAsync(int id)
        {
            return await _repo.GetByIdAsync(id);
        }

        public async Task<ServiceResult> CreateInvoice(CreateInvoiceDto dto)
        {
            if (dto.TableId <= 0)
                return new ServiceResult { Success = false, Message = "Bàn không hợp lệ" };

            if (dto.Items == null || dto.Items.Count == 0)
                return new ServiceResult { Success = false, Message = "Chưa có món ăn nào" };

            var table = await _repo.GetTableByIdAsync(dto.TableId);
            if (table == null)
                return new ServiceResult { Success = false, Message = "Không tìm thấy bàn" };

            decimal total = dto.Items.Sum(x => x.Quantity * x.Price);

            var invoice = new Invoice
            {
                TableId = dto.TableId,
                EmployeeId = dto.EmployeeId,
                CreatedDate = DateTime.Now,
                TotalAmount = total,
                Status = 0
            };

            await _repo.AddInvoiceAsync(invoice);
            await _repo.SaveChangesAsync(); // lấy invoice.Id

            foreach (var item in dto.Items)
            {
                var detail = new InvoiceDetail
                {
                    InvoiceId = invoice.Id,
                    FoodId = item.FoodId,
                    Quantity = item.Quantity,
                    Price = item.Price,
                    Status = 0
                };
                await _repo.AddInvoiceDetailAsync(detail);
            }

            table.IsActive = false;
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Tạo hóa đơn thành công" };
        }

        public async Task<ServiceResult> Add(Invoice inv)
        {
            if (inv == null)
                return new ServiceResult { Success = false, Message = "Dữ liệu không hợp lệ" };

            inv.CreatedDate = DateTime.Now;
            inv.Status = 0;

            await _repo.AddInvoiceAsync(inv);
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Tạo hóa đơn thành công" };
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var inv = await _repo.GetByIdAsync(id);
            if (inv == null)
                return new ServiceResult { Success = false, Message = "Không tìm thấy hóa đơn" };

            await _repo.RemoveInvoiceAsync(inv);
            await _repo.SaveChangesAsync();

            return new ServiceResult { Success = true, Message = "Xóa thành công" };
        }

        public async Task<List<Invoice>> SearchByDate(DateTime from, DateTime to)
        {
            return await _repo.SearchByDateAsync(from, to);
        }

        public async Task<decimal> TotalAmount(int id)
        {
            var invoice = await _repo.GetByIdAsync(id);
            if (invoice == null) return 0;

            return invoice.InvoiceDetails.Sum(x => x.Price * x.Quantity);
        }

        public async Task<ServiceResult> Pay(int tableId)
        {
            var invoices = await _repo.GetUnpaidByTableAsync(tableId);
            if (invoices.Count == 0)
                return new ServiceResult { Success = false, Message = "Bàn chưa có hóa đơn" };

            var table = await _repo.GetTableByIdAsync(tableId);
            if (table == null)
                return new ServiceResult { Success = false, Message = "Không tìm thấy bàn" };

            table.IsActive = true;

            foreach (var inv in invoices)
                inv.Status = 1;

            await _repo.SaveChangesAsync();

            return new ServiceResult
            {
                Success = true,
                Message = "Thanh toán thành công",
                Data = invoices
            };
        }
    }
}
