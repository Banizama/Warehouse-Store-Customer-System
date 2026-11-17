using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.ProgramEntities.Items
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
        [SetsRequiredMembers]

        public ElectronicItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int itemWaranty)
                            : base(itemTitle, itemDescription, itemPrice, warehouseId)
        {
            ItemWarranty = itemWaranty;
        }
    }
}
