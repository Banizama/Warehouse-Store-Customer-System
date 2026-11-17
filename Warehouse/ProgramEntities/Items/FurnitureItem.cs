using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Warehouse.ProgramEntities.Items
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
        [SetsRequiredMembers]
        public FurnitureItem(string itemTitle, string itemDescription, decimal itemPrice, int warehouseId, int furnitureWidth, int furnitureLength, int furnitureDepth) 
            : base(itemTitle, itemDescription, itemPrice, warehouseId)
        {
            FurnitureWidth = furnitureWidth;
            FurnitureHeight = furnitureLength;
            FurnitureDepth = furnitureDepth;
        }

    }
}
