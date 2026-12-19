using System;
using UnityEngine;

public class Entity_Combat : MonoBehaviour
{
    private Entity_SFX sfx;
    public event Action<float> onDoingPhysicalDamage;
    private Entity_VFX vfx;
    private Entity_Stats stats;
    [Header("Target detection")]
    [SerializeField] private Transform targetCheck;
    [SerializeField] private float targetCheckRadius = 1;
    [SerializeField] private LayerMask whatIsTarget;

    [Header("Status effect details")]
    [SerializeField] private float defaultDuration = 3f;
    [SerializeField] private float chillSlowMultiplier = .2f;
    [SerializeField] private float electrifyChargeBuildUp = .4f;
    [Space]
    [SerializeField] private float fireScale = .8f;
    [SerializeField] private float lightningScale = 2.5f;
    private void Awake()
    {
        vfx = GetComponent<Entity_VFX>();
        stats = GetComponent<Entity_Stats>();
        sfx = GetComponent<Entity_SFX>();
    }
    public void PerformAttack() //被调用的方法
    {
        bool targetGotHit = false;
        //每帧都在获取范围内的对象
        foreach (var target in GetDetectedColliders())
        {
            IDamagable damgable = target.GetComponent<IDamagable>();
            if (damgable == null)
                continue;
            float elementalDamage = stats.GetElementalDamage(out DamageType damageType, .6f);
            float damage = stats.GetPhysicalDamage(out bool isCrit, 1.5f);
            targetGotHit = damgable.TakeDamage(damage, transform, elementalDamage, damageType);    //调用对应对象的TakeDamage方法,转到了Health类
            if (damageType != DamageType.None) ApplyStatusEffect(target.transform, damageType);

            if (targetGotHit)
            {
                onDoingPhysicalDamage?.Invoke(damage);
                vfx.UpdateOnHitColor(damageType);
                vfx.CreateOnHitVFX(target.transform, isCrit);
                sfx.PlayAttackHit();
            }
        }
        if (targetGotHit == false)
            sfx?.PlayAttackMiss();
    }
    public void ApplyStatusEffect(Transform target, DamageType damageType, float scaleFactor = 1)
    {
        Entity_StatusHandler statusHandler = target.GetComponent<Entity_StatusHandler>();
        if (statusHandler == null) return;

        if (damageType == DamageType.Ice && statusHandler.CanBeApplied(DamageType.Ice))
            statusHandler.ApplyChillEffect(defaultDuration, chillSlowMultiplier);
        if (damageType == DamageType.Fire && statusHandler.CanBeApplied(DamageType.Fire))
        {
            scaleFactor = fireScale;
            float fireDamage = stats.offense.fireDamage.GetValue() * scaleFactor;
            statusHandler.ApplyBurnEffect(defaultDuration, fireDamage);
        }
        if (damageType == DamageType.Lightning && statusHandler.CanBeApplied(DamageType.Lightning))
        {
            scaleFactor = lightningScale;
            float lightningDamage = stats.offense.lightningDamage.GetValue() * scaleFactor;
            statusHandler.ApplyElectrifyEffect(defaultDuration, lightningDamage, electrifyChargeBuildUp);
        }

    }
    protected Collider2D[] GetDetectedColliders()
    {
        return Physics2D.OverlapCircleAll(targetCheck.position, targetCheckRadius, whatIsTarget);
    }

    private void OnDrawGizmos()
    {
        Gizmos.DrawWireSphere(targetCheck.position, targetCheckRadius);
    }
}
