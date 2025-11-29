using System.Collections.Generic;

namespace StarWarsWorld.Services.Views
{
    public class HeroView
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Faction { get; set; }
        public string Rank { get; set; } // Jedi або Sith
        public int Health { get; set; }
        public string EquippedItem { get; set; } 
        public List<AbilityView> Abilities { get; set; } = new List<AbilityView>();
    }
}
