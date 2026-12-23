using Microsoft.Data.SqlClient;
using System.Data;
using System.Diagnostics.CodeAnalysis;

namespace WarehouseProgram.ProgramEntities.Items
{
    public class FurnitureItem : Item
    {
        private int _furnitureWidth;
        public int FurnitureWidth
        {
            get
            {
                return _furnitureWidth;
            }
            set
            {
                if (value < 0)
                {
                    _furnitureWidth = 0;
                    throw new ArgumentException("Width cannot be less than 0");
                }

                else _furnitureWidth = value;
            }
        }

        private int _furnitureLength;
        public int FurnitureHeight
        {
            get
            {
                return _furnitureLength;
            }
            set
            {
                if (value < 0)
                {
                    _furnitureLength = 0;
                    throw new ArgumentException("Length cannot be less than 0");
                }

                else _furnitureLength = value;
            }
        }

        private int _furnitureDepth;
        public int FurnitureDepth
        {
            get
            {
                return _furnitureDepth;
            }
            set
            {
                if (value < 0)
                {
                    _furnitureDepth = 0;
                    throw new ArgumentException("Depth cannot be less than 0");
                }
                else _furnitureDepth = value;
            }
        }

        public override void InsertItemData(SqlCommand command)
        {
            command.Parameters.Add("@item_width", SqlDbType.Int).Value = this.FurnitureWidth;

            command.Parameters.Add("@item_height", SqlDbType.Int).Value = this.FurnitureHeight;

            command.Parameters.Add("@item_depth", SqlDbType.Int).Value = this.FurnitureDepth;

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = this.ItemId;

            command.CommandText = "insert into AllItems.FurnitureItems(item_width, item_height, item_depth, item_id) values(@item_width, @item_height, @item_depth, @item_id)";
        }

        public static void DeleteFurnitureItemData(SqlCommand command, int itemId)
        {
            command.Parameters.Clear();

            command.CommandText = "delete from AllItems.FurnitureItems where item_id = @item_id";

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;

            command.ExecuteNonQuery();
        }

        public override string ToString()
        {
            return $"""
                    | {"Id", 5} | {"Title",15} | {"Description", 20} | {"Price",10} | {"Depth",10} | {"Height",10} | {"Width",10} | {"SID",3} | {"WID",3} |
                    {new string('-', 104)}
                    | {this.ItemId,5} | {this.ItemTitle,15} | {this.ItemDescription, 20} | {this.ItemPrice,10} | {FurnitureDepth,10} | {FurnitureHeight,10} | {FurnitureWidth,10} | {this.StoreId,3} | {this.WarehouseId} |
                    """;
        }

        //[SetsRequiredMembers]
        //public FurnitureItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int furnitureWidth, int furnitureHeight, int furnitureDepth, int? storeId) 
        //    : base(itemTitle, itemDescription, itemPrice, warehouseId, storeId)
        //{
        //    FurnitureWidth = furnitureWidth;
        //    FurnitureHeight = furnitureHeight;
        //    FurnitureDepth = furnitureDepth;
        //}

    }
}
