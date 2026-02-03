using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class InvoiceDetail
    {
        public int Id { get; set; }

        public int InvoiceId { get; set; }

        public int FoodId { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public int Status { get; set; }

        public virtual Food Food { get; set; } = null!;

        public virtual Invoice Invoice { get; set; } = null!;
    }
}
