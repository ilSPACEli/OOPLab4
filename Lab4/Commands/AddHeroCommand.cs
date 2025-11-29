using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using StarWarsWorld.Services.Interfaces;

namespace StarWarsWorld.Commands
{
    public class AddHeroCommand : ICommand
    {
        private readonly IBattleService _service;

        public AddHeroCommand(IBattleService service)
        {
            _service = service;
        }

        public string Name => "add";
        public string Description => "Recruit a new hero";

        public void Execute()
        {
            Console.WriteLine("\n--- New Hero Recruitment ---");

            Console.Write("Enter Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Faction (e.g. Empire, Rebels): ");
            string faction = Console.ReadLine();

            Console.WriteLine("Choose Rank (1 - Jedi, 2 - Sith): ");
            string typeInput = Console.ReadLine();

            _service.RecruitHero(name, faction, typeInput);

            Console.WriteLine($"Successfully recruited {name}!\n");
        }
    }
}
