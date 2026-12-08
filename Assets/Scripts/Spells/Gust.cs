using UnityEngine;

public class Gust : SpellModule
{
    [SerializeField] private int manaCost;
    [SerializeField] private float force = 12.6f;
    public override SpellCastType CastType { get; } = SpellCastType.Press;
    private float lastCastTime = 3f;
    private int currentManaCost;

    private void Awake()
    {
        currentManaCost = manaCost;
    }

    private void Update()
    {
        if (lastCastTime < 3f)
        {
            lastCastTime += Time.deltaTime;

            if (lastCastTime >= 3f)
            {
                currentManaCost = manaCost;
            }
        }
    }

    public override void Cast(Player player)
    {
        int spillover = player.Stats.DecreaseMana(manaCost);

        if (player.Stats.DecreaseHealth(2 * spillover))
        {
            return;
        }

        currentManaCost += 1;
        lastCastTime = 0f;
        player.Motor.Gust(force);
    }
}
