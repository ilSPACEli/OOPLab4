using StarWarsWorld.Entities;
using StarWarsWorld.Services.Views;

namespace StarWarsWorld.Services.Mappers
{
    public static class HeroMapper
    {
        public static Hero ToDomain(HeroEntity entity, List<AbilityEntity> abilities)
        {
            Hero domainHero;
            if (entity.ClassType == "Sith")
            {
                domainHero = new Sith(entity.Name, entity.Faction);
                domainHero.EquippedItem = new Item("Red Lightsaber", 5, 0);
            }
            else
            {
                domainHero = new Jedi(entity.Name, entity.Faction);
                domainHero.EquippedItem = new Item("Jedi Robes", 0, 3);
            }

            domainHero.Health = entity.BaseHealth;

            foreach (var a in abilities)
            {
                Effect effect = a.EffectType == "Stunning" ? Effect.Stunning : Effect.Damage;
                domainHero.LearnAbility(new Ability(a.Name, a.Damage, effect));
            }
            return domainHero;
        }

        public static HeroView ToView(HeroEntity entity)
        {
            string itemDesc = entity.ClassType == "Sith" ? "Red Lightsaber (+5 ATK)" : "Jedi Robes (+3 DEF)";

            return new HeroView
            {
                Id = entity.Id,
                Name = entity.Name,
                Faction = entity.Faction,
                Rank = entity.ClassType,
                Health = entity.BaseHealth,
                EquippedItem = itemDesc
            };
        }
    }
}
