using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Food
    {
        public int Id { get; set; }

        public string FoodName { get; set; } = null!;

        public decimal Price { get; set; }

        public bool IsAvailable { get; set; }

        public string? ImagePath { get; set; }

        public virtual ICollection<FoodIngredient> FoodIngredients { get; set; } = new List<FoodIngredient>();

        public virtual ICollection<InvoiceDetail> InvoiceDetails { get; set; } = new List<InvoiceDetail>();
    }
}
