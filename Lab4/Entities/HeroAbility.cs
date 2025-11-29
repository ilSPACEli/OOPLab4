using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld.Entities
{
    public class HeroAbility
    {
        public int Id { get; set; }
        public int HeroId { get; set; }
        public int AbilityId { get; set; }
    }
}