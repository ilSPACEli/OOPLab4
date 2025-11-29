using System;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld
{
    public enum BattleType { Training, Ranked }

    public class BattleFactory
    {
        public BaseBattle CreateBattle(BattleType type)
        {
            switch (type)
            {
                case BattleType.Training: return new TrainingBattle();
                case BattleType.Ranked: return new RankedBattle();
                default: throw new ArgumentException("Unknown battle type");
            }
        }
    }
}
