using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.Collections.Generic;

namespace StarWarsWorld
{
    public class BattleResult
    {
        public Hero Winner { get; set; }
        public Hero Loser { get; set; }
        public List<string> TurnsLog { get; set; }
    }
}
