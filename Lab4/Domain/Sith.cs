using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public class Sith : Hero
    {
        public Sith(string name, string faction) : base(name, faction) { }

        public override void TakeDamage(int damage)
        {
            base.TakeDamage((int)(damage * 0.9));
        }
    }
}