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
    public class BattleRepository : IRepository<BattleHistory>
    {
        private readonly GalacticDbContext _context;

        public BattleRepository(GalacticDbContext context) => _context = context;

        public IEnumerable<BattleHistory> GetAll() => _context.BattleHistories;

        public BattleHistory GetById(int id) => null;

        public void Add(BattleHistory entity)
        {
            entity.Id = _context.BattleHistories.Count > 0 ? _context.BattleHistories.Max(b => b.Id) + 1 : 1;
            _context.BattleHistories.Add(entity);
        }
    }
}
