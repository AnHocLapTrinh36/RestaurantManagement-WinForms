using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class FoodIngredient
    {
        public int FoodId { get; set; }

        public int IngredientId { get; set; }

        public decimal QuantityUsed { get; set; }

        public virtual Food Food { get; set; } = null!;

        public virtual Ingredient Ingredient { get; set; } = null!;
    }
}
