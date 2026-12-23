using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Serialization;
using WarehouseProgram.ProgramEntities.Users;

namespace WarehouseProgram.ProgramEntities.Items
{
    [JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
    [JsonDerivedType(typeof(FoodProductItem), typeDiscriminator: "FoodProductItem")]
    [JsonDerivedType(typeof(ElectronicItem), typeDiscriminator: "ElectronicItem")]
    [JsonDerivedType(typeof(FurnitureItem), typeDiscriminator: "FurnitureItem")]
    public abstract class Item 
    {

        public int ItemId { get; set; }
        public string ItemTitle { get; set; } = string.Empty;
        public string ItemDescription { get; set; } = string.Empty;
        public string ItemType { get; set; } = string.Empty;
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
        public Warehouse? Warehouse { get; set; } = null;
        public int? StoreId { get; set; } = null;
        public Store? Store { get; set; }

        public abstract void InsertItemData(SqlCommand command);

        public abstract override string ToString();

        //[SetsRequiredMembers]
        //protected Item(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int? store_id)
        //{
        //    //ItemId = itemId;
        //    ItemTitle = itemTitle;
        //    ItemDescription = itemDescription;
        //    ItemPrice = itemPrice;
        //    WarehouseId = warehouseId;
        //    StoreId = store_id;
        //}
    }

   
}
