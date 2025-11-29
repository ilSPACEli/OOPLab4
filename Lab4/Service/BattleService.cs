using System;
using StarWarsWorld.Entities;
using StarWarsWorld.Repositories;
using StarWarsWorld.Services.Interfaces;
using StarWarsWorld.Services.Mappers;
using StarWarsWorld.Services.Views;

namespace StarWarsWorld.Services
{
    public class BattleService : IBattleService
    {
        private readonly HeroRepository _heroRepo;
        private readonly BattleRepository _battleRepo;
        private readonly BattleFactory _battleFactory;

        public BattleService(HeroRepository heroRepo, BattleRepository battleRepo)
        {
            _heroRepo = heroRepo;
            _battleRepo = battleRepo;
            _battleFactory = new BattleFactory();
        }

        public void RunBattle(int id1, int id2, BattleType type)
        {
            var entity1 = _heroRepo.GetById(id1);
            var entity2 = _heroRepo.GetById(id2);

            if (entity1 == null || entity2 == null) { Console.WriteLine("Heroes not found."); return; }

            var h1 = HeroMapper.ToDomain(entity1, _heroRepo.GetAbilitiesForHero(id1));
            var h2 = HeroMapper.ToDomain(entity2, _heroRepo.GetAbilitiesForHero(id2));

            BaseBattle battle = _battleFactory.CreateBattle(type);
            BattleResult result = battle.RunBattle(h1, h2);

            Console.WriteLine($"Winner: {result.Winner?.Name ?? "Draw"}");

            _battleRepo.Add(new BattleHistory
            {
                WinnerId = result.Winner != null ? (result.Winner.Name == entity1.Name ? entity1.Id : entity2.Id) : (int?)null,
                TurnLog = string.Join("\n", result.TurnsLog)
            });
        }

        public void PrintHistory()
        {
            foreach (var h in _battleRepo.GetAll())
                Console.WriteLine($"Battle ID: {h.Id} | Date: {h.Date} | Winner ID: {h.WinnerId}");
        }

        public IEnumerable<HeroView> GetAllHeroes()
        {
            var entities = _heroRepo.GetAll();
            var views = new List<HeroView>();

            foreach (var entity in entities)
            {
                views.Add(HeroMapper.ToView(entity));
            }
            return views;
        }

        public void RecruitHero(string name, string faction, string typeRaw)
        {
            string classType = typeRaw == "2" ? "Sith" : "Jedi";
            int hp = classType == "Jedi" ? 120 : 100;
            _heroRepo.Add(new HeroEntity { Name = name, Faction = faction, ClassType = classType, BaseHealth = hp });
        }
    }
}
