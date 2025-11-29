using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace StarWarsWorld
{
    public class TrainingBattle : BaseBattle
    {
        public override BattleResult RunBattle(Hero h1, Hero h2)
        {
            List<string> logs = new List<string>();
            int turns = 0;

            while (h1.Health > 10 && h2.Health > 10 && turns < MAX_TURNS)
            {
                turns++;
                h2.TakeDamage(h1.UseRandomAbility().Damage);
                if (h2.Health <= 10) break;
                h1.TakeDamage(h2.UseRandomAbility().Damage);
                logs.Add($"T{turns}: Training round complete.");
            }

            return new BattleResult { TurnsLog = logs };
        }
    }
}