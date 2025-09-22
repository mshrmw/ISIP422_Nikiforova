using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP422_Nikiforova
{
    internal class Product
    {
        public int ID = 1;
        public string Name;
        public int Price;
        public int Quantity;
        public bool IsInStock => Quantity > 0;
        public ;

    }
}
