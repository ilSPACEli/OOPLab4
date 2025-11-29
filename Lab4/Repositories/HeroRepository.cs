using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StarWarsWorld.Entities;
using StarWarsWorld.Repositories.Interfaces;
using System.Collections.Generic;
using System.Linq;

namespace StarWarsWorld.Repositories
{
    public class HeroRepository : IRepository<HeroEntity>
    {
        private readonly GalacticDbContext _context;

        public HeroRepository(GalacticDbContext context) => _context = context;

        public IEnumerable<HeroEntity> GetAll() => _context.Heroes;

        public HeroEntity GetById(int id) => _context.Heroes.FirstOrDefault(h => h.Id == id);

        public void Add(HeroEntity entity)
        {
            entity.Id = _context.Heroes.Count > 0 ? _context.Heroes.Max(h => h.Id) + 1 : 1;
            _context.Heroes.Add(entity);
        }

        public List<AbilityEntity> GetAbilitiesForHero(int heroId)
        {
            var abilityIds = _context.HeroAbilities
                .Where(ha => ha.HeroId == heroId)
                .Select(ha => ha.AbilityId).ToList();
            return _context.Abilities.Where(a => abilityIds.Contains(a.Id)).ToList();
        }
    }
}
