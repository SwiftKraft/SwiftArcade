namespace SwiftArcadeMode.Features.Humans.Perks.Content
{
    using InventorySystem.Items;
    using LabApi.Features.Wrappers;

    [Perk("Exhib", Rarity.Secret)]
    public class Exhibitionist(PerkInventory inv) : PerkTriggerCooldownBase(inv)
    {
        public override string Name => "Exhibitionist";

        public override string PerkDescription => "Flash enemies around you. ";

        public override void Effect() => TimedGrenadeProjectile.SpawnActive(Player.Position, ItemType.GrenadeFlash, Player, 0.1f);

        public override float GetCooldown(Player player) => 20f;
    }
}
