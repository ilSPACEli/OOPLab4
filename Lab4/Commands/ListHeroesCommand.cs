using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using StarWarsWorld.Services.Interfaces;

namespace StarWarsWorld.Commands
{
    public class ListHeroesCommand : ICommand
    {
        private readonly IBattleService _service;

        public ListHeroesCommand(IBattleService service)
        {
            _service = service;
        }

        public string Name => "list";
        public string Description => "Show all registered heroes";

        public void Execute()
        {
            var heroes = _service.GetAllHeroes();

            Console.WriteLine("\n--- Galactic Registry ---");
            foreach (var h in heroes)
            {
                Console.WriteLine($"ID: {h.Id} | Name: {h.Name} | Rank: {h.Rank} | Item: {h.EquippedItem}");
            }
            Console.WriteLine("-------------------------\n");
        }
    }
}