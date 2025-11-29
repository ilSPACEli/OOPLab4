using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public class Hero
    {
        public string Name { get; set; }
        public string Faction { get; set; }
        public int Health { get; set; }
        public List<Ability> KnownAbilities { get; set; } = new List<Ability>();
        public string LastLog { get; set; }
        public Item EquippedItem { get; set; }

        public Hero(string name, string faction)
        {
            Name = name;
            Faction = faction;
            Health = 100;
        }

        public void LearnAbility(Ability ability) => KnownAbilities.Add(ability);

        public Ability UseRandomAbility()
        {
            if (KnownAbilities.Count > 0)
            {
                var rnd = new Random();
                var ability = KnownAbilities[rnd.Next(KnownAbilities.Count)];

                int itemBonus = EquippedItem != null ? EquippedItem.AttackBonus : 0;
                int totalDamage = ability.Damage + itemBonus;

                var boostedAbility = new Ability(ability.Name, totalDamage, ability.Effect);

                GenerateLog(boostedAbility, itemBonus);
                return boostedAbility;
            }
            GenerateLog(null, 0);
            return new Ability("Struggle", 0);
        }

        public virtual void TakeDamage(int damage)
        {
            int defense = EquippedItem != null ? EquippedItem.DefenseBonus : 0;

            int actualDamage = Math.Max(0, damage - defense);

            Health -= actualDamage;
        }

        public void GenerateLog(Ability ability, int bonus)
        {
            if (ability != null)
            {
                string bonusText = bonus > 0 ? $" (+{bonus} from {EquippedItem.Name})" : "";
                LastLog = $"{Name} uses {ability.Name}{bonusText} dealing {ability.Damage} dmg!";
            }
            else
            {
                LastLog = $"{Name} has no abilities!";
            }
        }
    }
}
