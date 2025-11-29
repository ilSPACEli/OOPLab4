using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public class Jedi : Hero
    {
        public Jedi(string name, string faction) : base(name, faction)
        {
            Health = 120;
        }
    }
}
