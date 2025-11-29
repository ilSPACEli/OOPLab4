using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public enum Effect { None, Disarming, Stunning, Damage }

    public class Ability
    {
        public string Name { get; set; }
        public int Damage { get; set; }
        public Effect Effect { get; set; }

        public Ability(string name, int damage, Effect effect = Effect.None)
        {
            Name = name;
            Damage = damage;
            Effect = effect;
        }
    }
}