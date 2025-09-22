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
        public Category category;

        public Product(int Id, string name, int price, int quantity, Category category)
        {
            ID = Id;
            Name = name;
            Price = price;
            Quantity = quantity;
            this.category = category;
        }
        public override string ToString() { 
            return "Код " + ID + " Название " + Name + " Цена " + Price + " Количество " + Quantity + " Остался ли ещё товар на складе? " + IsInStock + " Категория " + category; 
        }

    }
}
