using UnityEngine;
using UnityEngine.UI;
public class Enemy_Health : Entity_Health
{
    private Enemy enemy=>GetComponent<Enemy>();//每次都会得到
    public override bool TakeDamage(float damage,Transform damageDealer, float elementDamage, DamageType damageType)
    {
      bool wasHit=  base.TakeDamage(damage, damageDealer,elementDamage,damageType);
        if (wasHit == false)
            return false;
        if (isDead)
            return false;
        if (damageDealer.GetComponent<Player>()!=null)
            enemy.TryEnterBattleState(damageDealer);
       return true;

    }
}
