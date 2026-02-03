using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Entities
{
    public class Ingredient
    {
        public int Id { get; set; }

        public string IngredientName { get; set; } = null!;

        public decimal Quantity { get; set; }

        public string Unit { get; set; } = null!;

        public decimal MinQuantity { get; set; }

        public virtual ICollection<FoodIngredient> FoodIngredients { get; set; } = new List<FoodIngredient>();
    }
}
