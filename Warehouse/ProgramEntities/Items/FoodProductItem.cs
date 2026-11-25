using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WarehouseProgram.ProgramEntities.Items
{
    public class FoodProductItem : Item
    {
        public DateTime ExpirationDate { get; set; }
        public string Ingredients { get; set; }

        public override void InsertItemData(SqlCommand command)
        {
            command.Parameters.Add("@expiration_date", SqlDbType.DateTime).Value = this.ExpirationDate;

            command.Parameters.Add("@ingredients", SqlDbType.VarChar).Value = this.Ingredients;

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = this.ItemId;

            command.CommandText = "insert into AllItems.DairyProducts(expiration_date, ingredients, item_id) values(@expiration_date, @ingredients,  @item_id)";

        }

        public static void DeleteFoodItemData(SqlCommand command, int itemId)
        {
            command.CommandText = "delete from AllItems.DairyProducts where item_id = @item_id";

            command.Parameters.Add("@item_id", SqlDbType.Int).Value = itemId;
        }

        [SetsRequiredMembers]
        public FoodProductItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, DateTime expirationDate, string ingredients, int? storeId) : base(itemTitle, itemDescription, itemPrice, warehouseId, storeId)
        {
            ExpirationDate = expirationDate;
            Ingredients = ingredients;
        }
    }
}

