using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public abstract class BaseBattle
    {
        protected const int MAX_TURNS = 40;
        public abstract BattleResult RunBattle(Hero h1, Hero h2);
    }
}
