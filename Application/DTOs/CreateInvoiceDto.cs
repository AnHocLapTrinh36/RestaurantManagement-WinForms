using DTO;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class CreateInvoiceDto
    {
        public int TableId { get; set; }
        public int EmployeeId { get; set; }
        public decimal TotalAmount { get; set; }
        public List<CreateInvoiceItemDto> Items { get; set; } = new();
    }
}
