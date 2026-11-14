using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.ProgramEntities
{
    public class Store
    {
        public int StoreID { get; set; }
        public string StoreName { get; set; }
        
        public Store(int shopID, string shopName)
        {
            StoreID = shopID;
            StoreName = shopName;
        }
    }
}
