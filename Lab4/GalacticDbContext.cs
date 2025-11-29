using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarWarsWorld.Entities;
using System.Collections.Generic;

namespace StarWarsWorld
{
    public class GalacticDbContext
    {
        public List<HeroEntity> Heroes { get; set; }
        public List<AbilityEntity> Abilities { get; set; }
        public List<HeroAbility> HeroAbilities { get; set; }
        public List<BattleHistory> BattleHistories { get; set; }

        public GalacticDbContext()
        {
            Heroes = new List<HeroEntity>();
            Abilities = new List<AbilityEntity>();
            HeroAbilities = new List<HeroAbility>();
            BattleHistories = new List<BattleHistory>();
            SeedData();
        }

        private void SeedData()
        {
            Heroes.Add(new HeroEntity { Id = 1, Name = "Luke Skywalker", Faction = "Rebel Alliance", BaseHealth = 120, ClassType = "Jedi" });
            Heroes.Add(new HeroEntity { Id = 2, Name = "Darth Vader", Faction = "Galactic Empire", BaseHealth = 150, ClassType = "Sith" });

            Abilities.Add(new AbilityEntity { Id = 1, Name = "Lightsaber Strike", Damage = 20, EffectType = "Damage" });
            Abilities.Add(new AbilityEntity { Id = 2, Name = "Force Push", Damage = 10, EffectType = "Stunning" });
            Abilities.Add(new AbilityEntity { Id = 3, Name = "Force Choke", Damage = 25, EffectType = "Damage" });

            HeroAbilities.Add(new HeroAbility { Id = 1, HeroId = 1, AbilityId = 1 });
            HeroAbilities.Add(new HeroAbility { Id = 2, HeroId = 1, AbilityId = 2 });
            HeroAbilities.Add(new HeroAbility { Id = 3, HeroId = 2, AbilityId = 1 });
            HeroAbilities.Add(new HeroAbility { Id = 4, HeroId = 2, AbilityId = 3 });
        }
    }
}
