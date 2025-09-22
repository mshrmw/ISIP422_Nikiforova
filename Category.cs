using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ISIP422_Nikiforova
{
    internal class Category
    {
        public int Id;
        public string Name;
        public Category(int id, string name)
        {
            Id = id;
            Name = name;
        }
        public override string ToString()
        {
            return "Код: " + Id + " Название: " + Name;
        }
    }
}
