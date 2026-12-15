using System.ComponentModel;
using WarehouseProgram.Enums;
using WarehouseProgram.Interfaces;
using WarehouseProgram.ProgramEntities.Items;
using WarehouseProgram.ProgramEntities.Users;
using WarehouseProgram.ProgramManagers;
using WarehouseProgram.ProgramRepositories;

namespace WarehouseProgram.UsersAction
{
    public class StoreWorkerAction : IRoleAction
    {
        private readonly ItemManager _itemManager;
        private readonly StoreRepository _storeRepository;
        private readonly User _user;
        private readonly IOutput _output;
        private readonly ProgramInputManager _inputManager;
        private readonly ItemSQL _itemRepository;


        //public Store Store { get; set; }

        public StoreWorkerAction(ItemManager itemManager, StoreRepository storeRepository, User user, IOutput output, ProgramInputManager inputManager, ItemSQL item)
        {
            _itemManager = itemManager;
            _storeRepository = storeRepository;
            _user = user;
            _output = output;
            _inputManager = inputManager;
            _itemRepository = item;
        }




        //public void SetStoreUsingUser(User user)
        //{
        //    var possibleStore = _storeRepository.GetStoreByStoreId(user.StoreId);

        //    if (possibleStore is not null) Store = possibleStore;
        //}


        //private void ChangeItemStoreIdProp()
        //{


        //    ChangeItemStoreIdInfo(_user.StoreId, )
        //}

        public void RoleAction()
        {

            if (_user.StoreId is int storeId)
            {
                int optionIndex = _inputManager.ArrowControls("==========| Choose Desirable Action |==========", ["See items in Stock", "Go Back"]);

                bool actionFlag = true;
            
                while (actionFlag)
                {
                    switch (optionIndex)
                    {
                        case 0:
                            ////var result = _itemRepository.GetItemsByStoreId(storeId);
                            ////var result = new List<int?>();
                            //string[] itemInfoArr = result.Values.Select(x => x.itemInfo).Append("Leave without seeing details").ToArray();
                            //ItemType[] itemTypeArr = result.Values.Select(x => x.itemType).ToArray();
                            //int[] itemIdArr = result.Keys.ToArray();
                            //int itemOptionIndex = _inputManager.ArrowControls("==========| Choose Item To See Details |==========", itemInfoArr);
                            //_output.WriteLine($"| {"Id",5} | {"Title",15} | {"Description",20} | {"Price",10} | {"WI",5} |");

                            ////Item? item = _itemRepository.GetItemById(itemIdArr[itemOptionIndex], itemTypeArr[itemOptionIndex]);
                            //Item? item = null; 
                            //if (itemOptionIndex == itemInfoArr.Length - 1)
                            //{
                            //    actionFlag = false;
                            //}
                            //else
                            //{
                            //    if (item is not null)
                            //    {
                            //        _output.Clear();
                            //        _output.WriteLine(item.ToString());
                            //        _output.WriteLine("Press any key to proceed");
                            //        Console.ReadKey(true);
                            //    }
                            //    actionFlag = false;
                            //}
                            break;


                    }
                }
            }
        }
    }
}
