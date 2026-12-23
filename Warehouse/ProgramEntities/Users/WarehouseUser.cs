using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.ProgramEntities.Users
{
    public class WarehouseUser(IItemRepository itemRepository) : User
    {
        public List<Item> Items { get; private set; } = new(); 

        public async override Task UserAction()
        {
            Items = await itemRepository.GetItemsByWarehouseIdAsync(WarehouseId);
            //return this;
        }
        //public WarehouseUser()
        //{ 
        //    UserAction();
        //}
    }
}
