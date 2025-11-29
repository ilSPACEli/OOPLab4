using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using StarWarsWorld;
using StarWarsWorld.Repositories;
using StarWarsWorld.Services;
using StarWarsWorld.Services.Interfaces;
using StarWarsWorld.Commands;
using System;

internal class Program
{
    private static void Main(string[] args)
    {
        GalacticDbContext context = new GalacticDbContext();
        HeroRepository heroRepo = new HeroRepository(context);
        BattleRepository battleRepo = new BattleRepository(context);

        IBattleService battleService = new BattleService(heroRepo, battleRepo);

        CommandManager cli = new CommandManager();
        cli.Register(new ListHeroesCommand(battleService));
        cli.Register(new AddHeroCommand(battleService));
        cli.Register(new FightCommand(battleService));

        Console.WriteLine("Welcome to Star Wars Battle Simulator!");
        cli.Run();
    }
}
