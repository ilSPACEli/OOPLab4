using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace StarWarsWorld
{
    public class RankedBattle : BaseBattle
    {
        public override BattleResult RunBattle(Hero h1, Hero h2)
        {
            h1.Health = 100; h2.Health = 100;
            List<string> logs = new List<string>();
            int turns = 0;

            while (h1.Health > 0 && h2.Health > 0 && turns < MAX_TURNS)
            {
                turns++;
                Ability a1 = h1.UseRandomAbility();
                h2.TakeDamage(a1.Damage);

                Ability a2 = h2.UseRandomAbility();
                h1.TakeDamage(a2.Damage);

                logs.Add($"T{turns}: {h1.LastLog} | {h2.LastLog}");
            }

            BattleResult result = new BattleResult { TurnsLog = logs };
            if (h1.Health > 0 && h2.Health <= 0)
            { 
               result.Winner = h1;
               result.Loser = h2; 
            }
            else if (h2.Health > 0 && h1.Health <= 0)
            { 
                result.Winner = h2; 
                result.Loser = h1; 
            }

            return result;
        }
    }
}
