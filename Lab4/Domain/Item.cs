using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public class Item
    {
        public string Name { get; set; }
        public int AttackBonus { get; set; }  
        public int DefenseBonus { get; set; } 

        public Item(string name, int attack, int defense)
        {
            Name = name;
            AttackBonus = attack;
            DefenseBonus = defense;
        }
    }
}
