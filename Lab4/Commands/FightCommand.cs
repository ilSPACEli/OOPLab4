using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using StarWarsWorld.Services.Interfaces;

namespace StarWarsWorld.Commands
{
    public class FightCommand : ICommand
    {
        private readonly IBattleService _service;

        public FightCommand(IBattleService service)
        {
            _service = service;
        }

        public string Name => "fight";
        public string Description => "Start a battle between two heroes";

        public void Execute()
        {
            Console.WriteLine("\n--- Setup Battle ---");

            Console.Write("Enter First Hero ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id1))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            Console.Write("Enter Second Hero ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id2))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            // У старому проекті ми питали тип дуелі (0 - Training, 1 - Ranked)
            Console.WriteLine("Choose Mode (0 - Training, 1 - Ranked): ");
            if (!int.TryParse(Console.ReadLine(), out int modeInt))
            {
                modeInt = 1; // За замовчуванням Ranked
            }

            BattleType type = (BattleType)modeInt;

            // Виклик методу сервісу
            _service.RunBattle(id1, id2, type);
        }
    }
}
