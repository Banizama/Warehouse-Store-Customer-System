using System.CodeDom;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.ProgramManagers
{
    public class ItemManager
    {
        private readonly ProgramInputManager _inputManager;
        private readonly ItemSQL _item;
        private readonly IOutput _output;

        public ItemManager(ProgramInputManager inputManager, ItemSQL item, IOutput output)
        {
            _inputManager = inputManager;
            _item = item;
            _output = output;
        }
        //public bool DeleteFoodItemFromDB()
        //{

        //}

        //public bool DeleteFurnitireItemFromDB()
        //{

        //}

        public bool DeleteItemFromDB(int itemId)
        {
            //return _item.DeleteItemByIdWithTransaction(itemId);
            return false;
        }

        public Item? GetItemById(int itemId, ItemType itemType)
        {
            //return _item.GetItemById(itemId, itemType);
            return null;
        }
        private (string, string, decimal, int, int?) ReadItemData()
        {
            string title = _inputManager.StringValueInput("Type title for item: ");

            string description = _inputManager.StringValueInput("Type description for item: ");

            decimal price = _inputManager.DecimalValueInput("Type price for item: ");

            int warehouseId = _inputManager.IntValueInput("Type warehouse ID for item: ");

            int rawStoreId = _inputManager.IntValueInput("Type store ID for item(press Enter to omit this part): ");

            int? storeId = rawStoreId == -1 ? null : rawStoreId;

            return (title, description, price, warehouseId, storeId);
        }

        public void ReadElectronicItemDataAndInsertIntoDB()
        {
            var item = ReadItemData();

            int warranty = 0;
            while (true)
            {
                warranty = _inputManager.IntValueInput("Type warranty for item: ");
                if (warranty < 0)
                    _output.WriteLine("Warranty cannot be less than 0");
                else break;
            }

            //_item.InsertItemWithTransaction(new ElectronicItem(item.Item1, item.Item2, item.Item3, item.Item4, warranty, item.Item5), ItemType.Electronic);
            _output.WriteLine("Type any key to proceed");
            Console.ReadKey(true);
        }


        public void ReadFoodItemDataAndInsertIntoDB()
        {
            var item = ReadItemData();

            string ingredients = _inputManager.StringValueInput("Type ingredients for item: ");

            DateTime expirationDate = _inputManager.DateTimeValueInput("Type expiration date(\"yyyy-MM-dd\", \"dd.MM.yyyy\", \"dd/MM/yyyy\"): ");


            //_item.InsertItemWithTransaction(new FoodProductItem(item.Item1, item.Item2, item.Item3, item.Item4, expirationDate, ingredients, item.Item5), ItemType.Food);
            _output.WriteLine("Type any key to proceed");
            Console.ReadKey(true);
        }

        public void ReadFurnitureItemDataAndInsertIntoDB()
        {
            var item = ReadItemData();

            int width = 0;
            int length = 0;
            int depth = 0;
            while (true)
            {
                width = _inputManager.IntValueInput("Type furniture width: ");

                if (width < 0)
                    _output.WriteLine("Width cannot be less than 0");
                else break;
            }
            while (true)
            {
                length = _inputManager.IntValueInput("Type furniture length: ");

                if (length < 0)
                    _output.WriteLine("Length cannot be less than 0");
                else break;
            }
            while (true)
            {
                depth = _inputManager.IntValueInput("Type furniture depth: ");

                if (depth < 0)
                    _output.WriteLine("Depth cannot be less than 0");
                else break;
            }
            //_item.InsertItemWithTransaction(new FurnitureItem(item.Item1, item.Item2, item.Item3, item.Item4, width, length, depth, item.Item5), ItemType.Furniture);

            _output.WriteLine("Type any key to proceed");
            Console.ReadKey(true);
        }
    }
}

