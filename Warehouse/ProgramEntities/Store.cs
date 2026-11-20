using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Warehouse.ProgramEntities.Items;

namespace Warehouse.ProgramEntities
{
    public class Store
    {
        public int StoreID { get; set; }
        public string StoreName { get; set; }

        public List<Item> storedItems;
        
        public Store(int shopID, string shopName)
        {
            StoreID = shopID;
            StoreName = shopName;
        }
    }
}
