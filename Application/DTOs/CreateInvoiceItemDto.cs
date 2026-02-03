using System;
using System.Collections.Generic;
using System.Text;

namespace DTO
{
    public class CreateInvoiceItemDto
    {
        public int FoodId {  get; set; }
        public int Quantity {  get; set; }
        public decimal Price { get; set; }
    }
}
