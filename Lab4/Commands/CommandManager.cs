using System;
using System.Collections.Generic;
using System.Linq;

namespace StarWarsWorld.Commands
{
    public class CommandManager
    {
        private readonly List<ICommand> _commands = new List<ICommand>();

        public void Register(ICommand command)
        {
            _commands.Add(command);
        }

        public void Run()
        {
            while (true)
            {
                Console.WriteLine("\nAvailable commands:");
                foreach (var cmd in _commands)
                {
                    Console.WriteLine($"  {cmd.Name} - {cmd.Description}");
                }
                Console.WriteLine("  exit - Close program");

                Console.Write("\n> ");
                string input = Console.ReadLine()?.ToLower().Trim();

                if (input == "exit") break;

                var command = _commands.FirstOrDefault(c => c.Name == input);
                if (command != null)
                {
                    command.Execute();
                }
                else
                {
                    Console.WriteLine("Unknown command.");
                }
            }
        }
    }
}
