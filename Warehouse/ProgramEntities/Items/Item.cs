using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace WarehouseProgram.ProgramEntities.Items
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
                {
                    _itemPrice = 0;
                    throw new ArgumentException("Price cannot be less than 0");
                }
                else _itemPrice = value;
            }
        }
        public int WarehouseId { get; set; }
        public required string ItemType { get; set; }
        public int? StoreId { get; set; } = null;

        public abstract void InsertItemData(SqlCommand command);

        public abstract override string ToString();

        [SetsRequiredMembers]
        protected Item(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int? store_id)
        {
            //ItemId = itemId;
            ItemTitle = itemTitle;
            ItemDescription = itemDescription;
            ItemPrice = itemPrice;
            WarehouseId = warehouseId;
            StoreId = store_id;
        }
    }

   
}
