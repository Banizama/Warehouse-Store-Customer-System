using Warehouse.ProgramEntities.Items;
using Warehouse.ProgramRepositories;

namespace Warehouse.ProgramManagers
{
    public class ItemCreatorManager
    {
        private readonly ProgramInputManager _inputManager;
        private readonly ItemSQL _item;

        public ItemCreatorManager(ProgramInputManager inputManager, ItemSQL item)
        {
            _inputManager = inputManager;
            _item = item;
        }



        public void CreateElectronicItem()
        {
            string title = _inputManager.StringValueInput("Type title for item: ");

            string description = _inputManager.StringValueInput("Type description for item: ");

            decimal price = _inputManager.DecimalValueInput("Type price for item: ");

            int warehouseId = _inputManager.IntValueInput("Type warehouse ID for item: ");

            int warranty = _inputManager.IntValueInput("Type warranty for item: ");


            _item.InsertElectronicItem(new ElectronicItem(title, description, price, warehouseId, warranty));
        }

        internal void CreateFoodItem()
        {
            string title = _inputManager.StringValueInput("Type title for item: ");

            string description = _inputManager.StringValueInput("Type description for item: ");

            decimal price = _inputManager.DecimalValueInput("Type price for item: ");

            int warehouseId = _inputManager.IntValueInput("Type warehouse ID for item: ");

            string ingredients = _inputManager.StringValueInput("Type ingredients for item: ");

            DateTime expirationDate = _inputManager.DateTimeValueInput("Type expiration date(example: yyyy-mm-dd or dd.mm.yyyy): ");

            _item.In
        }
    }
}
