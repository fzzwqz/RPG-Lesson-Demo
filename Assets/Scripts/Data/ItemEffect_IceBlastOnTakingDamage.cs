using Unity.VisualScripting;
using UnityEngine;
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Ice Blast", fileName = "Item effect data  - ice blast on taking damage")]

public class ItemEffect_IceBlastOnTakingDamage : ItemEffect_DataSO
{
    [SerializeField] private float iceDamage;
    [SerializeField] private LayerMask whatIsEnemy;

    [Space]
    [SerializeField] private float healthPercentTrigger = .25f;
    [SerializeField] private float cooldown;
    private float lastTimeUsed=-999f;
    [Header("Vfx Objects")]
    [SerializeField] private GameObject iceBlastVfx;
    [SerializeField] private GameObject onHitVfx;
    public override void ExecuteEffect()
    {
        if (lastTimeUsed > Time.time)
        {
            lastTimeUsed = -999f;
        }
        bool noCooldown=Time.time > lastTimeUsed+cooldown;
        bool reachedThreshold = player.health.GetHealthPercent() <= healthPercentTrigger;
        Debug.Log(player.health.GetHealthPercent());
        Debug.Log($"当前血量百分比: {player.health.GetHealthPercent()}, 触发阈值: {healthPercentTrigger}");
        Debug.Log($"当前时间: {Time.time}, 上次使用时间: {lastTimeUsed}, 冷却: {cooldown}, 是否能触发CD: {noCooldown}");
        if (noCooldown&&reachedThreshold)
        {
            player.vfx.CreateEffectOf(iceBlastVfx, player.transform);
            lastTimeUsed = Time.time;
            DamageEnemiesWithIce();
        }

    }
    private void DamageEnemiesWithIce()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(player.transform.position, 1.5f, whatIsEnemy);
        foreach(var target in enemies)
        {
            IDamagable damagable =target.GetComponent<IDamagable>();
            bool targetGotHit = damagable.TakeDamage(0, player.transform,iceDamage,DamageType.Ice);
            Entity_StatusHandler statusHandler=target.GetComponent<Entity_StatusHandler>();
            statusHandler?.ApplyChillEffect(3f, .7f);
            if (targetGotHit)
                player.vfx.CreateEffectOf(onHitVfx, target.transform);
        }
    }
    public override void Subscribe(Player player)
    {
        base.Subscribe(player);
        player.health.OnTakingDamage += ExecuteEffect;
    }
    public override void Unsubscribe( ) 
    {
        base.Unsubscribe( );
        player.health.OnTakingDamage -= ExecuteEffect;
        player=null;
    
    }
}
