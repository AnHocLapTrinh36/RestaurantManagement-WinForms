using Application.Interfaces;
using Domain.Entities;
using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Services
{
    public class DiningTableService
    {
        private readonly IDiningTableRepository _tableRepo;

        public DiningTableService(IDiningTableRepository tableRepo)
        {
            _tableRepo = tableRepo;
        }

        public async Task<List<DiningTable>> GetAll()
        {
            return await _tableRepo.GetAllAsync();
        }

        public async Task<ServiceResult> Add(string table)
        {
            table = table?.Trim();

            if (string.IsNullOrWhiteSpace(table))
                return new ServiceResult
                {
                    Success = false,
                    Message = "Tên bàn không được để trống"
                };

            bool exist = await _tableRepo.ExistsByNameAsync(table);
            if (exist)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Bàn đã tồn tại"
                };

            DiningTable tableAdd = new DiningTable
            {
                TableName = table,
                IsActive = true
            };

            try
            {
                await _tableRepo.AddAsync(tableAdd);
                await _tableRepo.SaveChangesAsync();
                return new ServiceResult
                {
                    Success = true,
                    Message = "Thêm bàn thành công"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Lỗi " + ex.Message
                };
            }
        }

        public async Task<ServiceResult> ChangeStatus(int id)
        {
            var table = await _tableRepo.GetByIdAsync(id);
            if (table == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Không tìm thấy bàn"
                };

            table.IsActive = true;

            try
            {
                await _tableRepo.SaveChangesAsync();
                return new ServiceResult
                {
                    Success = true,
                    Message = "Dọn bàn thành công"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = "Lỗi " + ex.Message
                };
            }
        }

        public async Task<ServiceResult> Update(DiningTable table)
        {
            var existing = await _tableRepo.GetByIdAsync(table.Id);
            if (existing == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Không tìm thấy bàn cần sửa"
                };

            existing.TableName = table.TableName;
            existing.IsActive = table.IsActive;

            try
            {
                await _tableRepo.SaveChangesAsync();
                return new ServiceResult
                {
                    Success = true,
                    Message = "Cập nhật bàn thành công"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }

        public async Task<ServiceResult> Delete(int id)
        {
            var table = await _tableRepo.GetByIdAsync(id);
            if (table == null)
                return new ServiceResult
                {
                    Success = false,
                    Message = "Không tìm thấy bàn"
                };

            try
            {
                await _tableRepo.DeleteAsync(table);
                await _tableRepo.SaveChangesAsync();
                return new ServiceResult
                {
                    Success = true,
                    Message = "Xóa bàn thành công"
                };
            }
            catch (Exception ex)
            {
                return new ServiceResult
                {
                    Success = false,
                    Message = ex.Message
                };
            }
        }
    }
}