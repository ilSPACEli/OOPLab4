using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld.Entities
{
    public class AbilityEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Damage { get; set; }
        public string EffectType { get; set; }
    }
}
