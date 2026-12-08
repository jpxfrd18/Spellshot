using UnityEngine;

public class Launch : SpellModule
{
    [SerializeField] private int manaCost;
    public override SpellCastType CastType { get; } = SpellCastType.Press;

    public override void Cast(Player player)
    {
        int spillover = player.Stats.DecreaseMana(manaCost);

        if (player.Stats.DecreaseHealth(2 * spillover))
        {
            return;
        }

        player.Motor.Launch(player.AimForward);

    }
}
