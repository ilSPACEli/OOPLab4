using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld.Entities
{
    public class HeroEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Faction { get; set; }
        public int BaseHealth { get; set; }
        public string ClassType { get; set; } // "Jedi" або "Sith"
    }
}
