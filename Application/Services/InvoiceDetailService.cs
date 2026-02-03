using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class InvoiceDetailService
    {
        private readonly IInvoiceDetailRepository _repo;

        public InvoiceDetailService(IInvoiceDetailRepository repo)
        {
            _repo = repo;
        }

        
        public async Task<ServiceResult> AddFood(int invoiceId, int foodId, int quantity)
        {
            if (quantity <= 0)
                return new ServiceResult { Success = false, Message = "So luong phai lon hon 0" };

            var invoice = await _repo.GetInvoiceAsync(invoiceId);
            if (invoice == null)
                return new ServiceResult { Success = false, Message = "Hoa don khong ton tai" };

            var food = await _repo.GetFoodAsync(foodId);
            if (food == null)
                return new ServiceResult { Success = false, Message = "Mon an khong ton tai" };

            try
            {
                var detail = new InvoiceDetail
                {
                    InvoiceId = invoiceId,
                    FoodId = foodId,
                    Quantity = quantity,
                    Price = food.Price,
                    Status = 0 // chờ nấu
                };

                await _repo.AddAsync(detail);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Them mon vao hoa don thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi them mon: " + ex.Message
                };
            }
        }

       
        public async Task<ServiceResult> ChangeStatus(int invoiceDetailId, int newStatus)
        {
            var detail = await _repo.GetDetailAsync(invoiceDetailId);
            if (detail == null)
                return new ServiceResult { Success = false, Message = "Khong tim thay mon an trong hoa don" };

            try
            {
                // từ chờ nấu -> đang nấu => trừ nguyên liệu
                if (detail.Status == 0 && newStatus == 1)
                {
                    foreach (var fi in detail.Food.FoodIngredients)
                    {
                        var ingredient = fi.Ingredient;
                        decimal need = fi.QuantityUsed * detail.Quantity;

                        if (ingredient.Quantity < need)
                        {
                            return new ServiceResult
                            {
                                Success = false,
                                Message = $"Không đủ nguyên liệu: {ingredient.IngredientName}"
                            };
                        }

                        ingredient.Quantity -= need;
                    }
                }

                detail.Status = newStatus;

                // nếu huỷ món => huỷ hóa đơn
                if (newStatus == 3)
                {
                    detail.Invoice.Status = 2;
                }

                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Cap nhat trang thai thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi cap nhat trang thai: " + ex.Message
                };
            }
        }

       
        public async Task<ServiceResult> Delete(int id)
        {
            var detail = await _repo.GetDetailAsync(id);
            if (detail == null)
                return new ServiceResult { Success = false, Message = "Khong tim thay mon can xoa" };

            if (detail.Status != 0)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Chi xoa mon khi chua che bien"
                };

            try
            {
                await _repo.RemoveAsync(detail);
                await _repo.SaveChangesAsync();

                return new ServiceResult
                {
                    Success = true,
                    Message = "Xoa mon thanh cong"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Loi khi xoa mon: " + ex.Message
                };
            }
        }

       
        public async Task<List<object>> GetWaitingDishes()
        {
            var list = await _repo.GetByStatusAsync(0);

            return list.Select(x => new
            {
                x.Id,
                FoodName = x.Food.FoodName,
                x.Quantity,
                TableName = x.Invoice.Table.TableName
            }).Cast<object>().ToList();
        }

        public async Task<List<object>> GetServedWatingDishes()
        {
            var list = await _repo.GetByStatusAsync(1);

            return list.Select(x => new
            {
                x.Id,
                FoodName = x.Food.FoodName,
                x.Quantity,
                TableName = x.Invoice.Table.TableName
            }).Cast<object>().ToList();
        }

        public async Task<List<object>> GetHistory(string foodName, DateTime? date)
        {
            var list = await _repo.GetHistoryAsync();

            if (!string.IsNullOrWhiteSpace(foodName))
                list = list.Where(x => x.Food.FoodName.Contains(foodName)).ToList();

            if (date.HasValue)
            {
                var d = date.Value.Date;
                list = list.Where(x => x.Invoice.CreatedDate.Date == d).ToList();
            }

            return list.Select(x => new
            {
                FoodName = x.Food.FoodName,
                x.Quantity,
                TableName = x.Invoice.Table.TableName,
                Date = x.Invoice.CreatedDate,
                x.Status
            }).Cast<object>().ToList();
        }
    }
}
