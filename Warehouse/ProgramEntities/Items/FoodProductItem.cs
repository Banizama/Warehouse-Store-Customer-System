using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.ProgramEntities.Items
{
    public class FoodProductItem : Item
    {
        public DateTime ExpirationDate { get; set; }
        public string Ingredients { get; set; }

        [SetsRequiredMembers]
        public FoodProductItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, DateTime expirationDate, string ingredients) : base(itemTitle, itemDescription, itemPrice, warehouseId)
        {
            ExpirationDate = expirationDate;
            Ingredients = ingredients;
        }
    }
}
}
