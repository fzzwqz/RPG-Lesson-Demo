using System.Collections;
using UnityEditor;
using UnityEditor.Rendering;
using UnityEngine;
using UnityEngine.Assertions.Must;
using UnityEngine.UIElements;

public class Entity_StatusHandler : MonoBehaviour
{
    private Entity entity;
    private Entity_VFX entityVfx;
    private Entity_Stats stats;
    private Entity_Health entityHealth;
    private DamageType damageType=DamageType.None;

    [Header("Electrify effect details")]
    [SerializeField] private GameObject lightingStrikeVfx;
    [SerializeField] private float currentCharge;
    [SerializeField] private float maximumCharge = 1;
    private Coroutine electrifyCo;
    
    private void Awake()
    {
        stats=GetComponent<Entity_Stats>();
        entity = GetComponent<Entity>();
        entityVfx = GetComponent<Entity_VFX>();
        entityHealth = GetComponent<Entity_Health>();
    }
    public void ApplyElectrifyEffect(float duration,float damage,float charge)
    {
        float lightningResistance = stats.GetElementalResistance(DamageType.Lightning);
        float finalCharge = charge * (1 - lightningResistance);
        currentCharge += finalCharge;
        if (currentCharge >= maximumCharge)
        {
            DoLightningStrike(damage);
            StopElectrifyEffect();
            return;
        }
        if (electrifyCo != null) StopCoroutine(electrifyCo);
        electrifyCo = StartCoroutine(ElectrifyEffectCo(duration));
    }
    private void StopElectrifyEffect()
    {
        damageType = DamageType.None;
        currentCharge = 0;
        entityVfx.StopAllVfx();
    }
    private IEnumerator ElectrifyEffectCo(float duration)
    {
        damageType = DamageType.Lightning;
        entityVfx.PlayOnStatusVfx(duration, DamageType.Lightning);
        yield return new WaitForSeconds(duration);
        StopElectrifyEffect();
    }
    private void DoLightningStrike(float damage)
    {
        Instantiate(lightingStrikeVfx, transform.position, Quaternion.identity);
        entityHealth.ReduceHealth(damage);
    }

    public void ApplyBurnEffect(float duration,float fireDamage)
    {
        float fireResistance = stats.GetElementalResistance(DamageType.Fire);
        float finalDamage = fireDamage * (1 - fireResistance);
        StartCoroutine(BurnEffectCo(duration, fireDamage));
    }
    private IEnumerator BurnEffectCo(float duration,float totalDamage)
    {
        damageType = DamageType.Fire;
        entityVfx.PlayOnStatusVfx(duration, DamageType.Fire);
        int ticksPerSecond = 2;
        int tickCount =Mathf.RoundToInt( ticksPerSecond * duration);

        float damagePerTick=totalDamage/tickCount;
        float tickInterval = 1f / ticksPerSecond;

        for(int i=0;i<tickCount ;i++)
        {
            entityHealth.ReduceHealth(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }
        damageType = DamageType.None;
    }
    public void ApplyChillEffect(float duration,float slowMultiplier)
    {
        float iceResistance = stats.GetElementalResistance(DamageType.Ice);
        float finalDuration = duration * (1 - iceResistance);
        StartCoroutine(ChilledEffectCo(finalDuration,slowMultiplier));
    }
    private IEnumerator ChilledEffectCo(float duration,float slowMultiplier)
    {
        entity.SlowDownEntity(duration, slowMultiplier);
        damageType = DamageType.Ice;
        entityVfx.PlayOnStatusVfx(duration, DamageType.Ice);

        yield return new WaitForSeconds(duration);
        damageType = DamageType.None;
    }
    public bool CanBeApplied(DamageType type)
    {
        if(type==DamageType.Lightning&&damageType==DamageType.Lightning)
            return true;
        return damageType == DamageType.None;
    }

}
