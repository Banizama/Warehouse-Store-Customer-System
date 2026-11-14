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
        private int _itemWaranty;
        public int ItemWaranty
        {
            get
            {
                return _itemWaranty;
            }
            set
            {
                if (value < 0)
                    _itemWaranty = 0;
                else _itemWaranty = value;
            }
        }
        [SetsRequiredMembers]

        public ElectronicItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int itemWaranty)
                            : base(itemTitle, itemDescription, itemPrice, warehouseId)
        {
            ItemWaranty = itemWaranty;
        }
    }
}
