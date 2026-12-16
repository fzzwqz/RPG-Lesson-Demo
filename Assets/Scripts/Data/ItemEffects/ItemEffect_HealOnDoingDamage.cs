using UnityEngine;
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Heal on doing damage", fileName = "Item effect data  - Heal on doing phys damage")]

public class ItemEffect_HealOnDoingDamage :ItemEffect_DataSO
{
    [SerializeField] private float percentHealedOnAttack = .2f;

    public override void Subscribe(Player player)
    {
        base.Subscribe(player);
        player.combat.onDoingPhysicalDamage += HealOnDoingDamage;
    }
    public override void Unsubscribe()
    {
        base.Unsubscribe();
        player.combat.onDoingPhysicalDamage -= HealOnDoingDamage;
        player=null;
    }
    private void HealOnDoingDamage(float damage)
    {
        player.health.IncreaseHealth(damage*percentHealedOnAttack);
    }

}
