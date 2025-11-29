using StarWarsWorld.Entities;
using StarWarsWorld.Services.Views;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StarWarsWorld.Services.Interfaces
{
    public interface IBattleService
    {
        void RunBattle(int hero1Id, int hero2Id, BattleType type);
        void PrintHistory();
        IEnumerable<HeroView> GetAllHeroes();
        void RecruitHero(string name, string faction, string type);
    }
}