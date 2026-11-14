using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.ProgramEntities.Items
{
    public abstract class Item
    {

        public int ItemId { get; set; }
        public required string ItemTitle { get; set; }
        public required string ItemDescription { get; set; }
        private decimal _itemPrice;
        public decimal ItemPrice
        {
            get
            {
                return _itemPrice;
            }
            set
            {
                if (value < 0)
                    _itemPrice = 0;
                else _itemPrice = value;
            }
        }
        public int WarehouseId { get; set; }
        public string ItemType { get; set; }

        [SetsRequiredMembers]
        protected Item(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId)
        {
            //ItemId = itemId;
            ItemTitle = itemTitle;
            ItemDescription = itemDescription;
            ItemPrice = itemPrice;
            WarehouseId = warehouseId;
        }
    }

    public class FoodProduct : Item
    {
        public DateTime ExpirationDate { get; set; }
        public string Ingredients { get; set; }

        [SetsRequiredMembers]
        public FoodProduct(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, DateTime expirationDate, string ingredients) : base(itemTitle, itemDescription, itemPrice, warehouseId)
        {   
            ExpirationDate = expirationDate;
            Ingredients = ingredients;
        }
    }
}
