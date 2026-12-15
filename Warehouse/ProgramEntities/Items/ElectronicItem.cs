using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace WarehouseProgram.ProgramEntities.Items
{
    public class ElectronicItem : Item
    {
        private int _itemWarranty;
        public int ItemWarranty
        {
            get
            {
                return _itemWarranty;
            }
            set
            {
                if (value < 0)
                {
                    _itemWarranty = 0;
                    throw new ArgumentException("Warranty cannot be less than 0");
                }
                else _itemWarranty = value;
            }
        }

        public override void InsertItemData(SqlCommand command)
        {
            command.Parameters.Add("@item_waranty", SqlDbType.Int).Value = this.ItemWarranty;

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = this.ItemId;

            command.CommandText = "insert into AllItems.ElectronicItems(item_waranty, item_id) values(@item_waranty, @item_id)";
        }

        public static void DeleteElectronicItemData(SqlCommand command, int itemId)
        {
            command.Parameters.Clear();

            command.CommandText = "delete from AllItems.ElectronicItems where item_id = @item_id";

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

            command.ExecuteNonQuery();
        }

        public override string ToString()
        {
            return $"""
                | {"Id",5} | {"Title",15} | {"Description", 20} | {"Price",10} | {"Warranty",10} | {"SID",3} | {"WID",3} |
                {new string('-', 88)}
                | {this.ItemId,5} | {this.ItemTitle,15} | {this.ItemDescription, 20} | {this.ItemPrice,10} | {ItemWarranty,10} | {this.StoreId,3} | {this.WarehouseId, 3} |
                """;
        }

        //[SetsRequiredMembers]
        //public ElectronicItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int itemWarranty, int? storeId)
        //                    : base(itemTitle, itemDescription, itemPrice, warehouseId, storeId)
        //{
        //    ItemWarranty = itemWarranty;
        //}
    }
}
