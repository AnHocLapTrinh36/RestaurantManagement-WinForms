using System;
using System.Collections.Generic;
using System.Text;

namespace Application.DTOs
{
    public class RecipeItemVM
    {
        public int IngredientId { get; set; }
        public string IngredientName { get; set; }
        public decimal Quantity { get; set; }
    }
}
