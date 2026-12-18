using System;
using System.Runtime.InteropServices;
using Unity.PlasticSCM.Editor.WebApi;
using UnityEngine;
using UnityEngine.UI;

public class Entity_Health : MonoBehaviour,IDamagable
{
    public event Action OnTakingDamage;
    public event Action UpdateHealthBar;
    private Slider Health_Slider;
    private Entity entity;
    private Entity_VFX entityVfx;
    private Entity_Stats entityStats;
    private Entity_DropManager dropManager;
    private bool miniHealthBarActive;
    [SerializeField]protected bool isDead;
    [SerializeField]protected float currentHealth;
    [Header("Health regen")]
    [SerializeField] private float regenInterval = 1;           //????,????????????
    [SerializeField] private bool canRegenerateHealth = true;

    [Header("On Damage Knockback")]
    [SerializeField] private Vector2 knockbackPower=new Vector2(1.4f,2.5f);//??health?????combat?,???????????????????
    [SerializeField] private Vector2 heavyKnockbackpower = new Vector2(7, 7);
    [SerializeField] private float knockbackDuration=.2f; 
    [SerializeField] private float heavyKnockbackDuration = .5f;
    [Header("On Heavy Damage")]
    [SerializeField] private float heavyDamageThreshold = .3f;
    protected virtual void Awake()
    {
        entityVfx = GetComponent<Entity_VFX>();
        entity = GetComponent<Entity>();
        Health_Slider = GetComponentInChildren<Slider>();
        entityStats = GetComponent<Entity_Stats>();
        dropManager = GetComponent<Entity_DropManager>();
        SetupHealth();
    }

    private void SetupHealth()
    {
        currentHealth = entityStats.GetMaxHealth();
        UpdateHealthBar += UpdateHealthSlider;
        UpdateHealthSlider();

        InvokeRepeating(nameof(RegenerateHealth), 0, regenInterval);
    }

    public virtual bool TakeDamage(float damage,Transform damageDealer,float elementalDamage, DamageType damageType)
    {
        if (isDead)
            return false;
        if (AtttackEvaded())
        {
            Debug.Log($"{gameObject.name} evaded the attack!");
            return false;
        }
        Entity_Stats attackerStats = damageDealer.GetComponent<Entity_Stats>();
        float armorReduction = attackerStats != null ? attackerStats.GetArmorReduction() : 0;

        float mitigation = entityStats.GetArmorMitigation(armorReduction);
        float physicalDamageTaken = damage * (1 - mitigation);

        float resistance = entityStats.GetElementalResistance(damageType);
        float elementalDamageTaken = elementalDamage * (1 - resistance);

        TakeKnockback(damageDealer, physicalDamageTaken);
        ReduceHealth(physicalDamageTaken+elementalDamageTaken);
        OnTakingDamage?.Invoke();
        return true;
    }
    private bool AtttackEvaded()
    {
        return UnityEngine.Random.Range(0, 100) < entityStats.GetEvasion();
    }
    private void UpdateHealthSlider()
    {
        if (Health_Slider == null/*&&Health_Slider.gameObject.activeSelf*/)
            return;
        Health_Slider.value = currentHealth / entityStats.GetMaxHealth();
    }
    public void EnableHealthBar(bool enable)=>Health_Slider?.gameObject.SetActive(enable);
    public float GetCurrentHealth() => currentHealth;
    public float GetHealthPercent()
    {
        return currentHealth / entityStats.GetMaxHealth();
    }
    private void RegenerateHealth()
    {
        if (canRegenerateHealth == false) return;
        float regenAmount = entityStats.resources.healthRegen.GetValue();
        IncreaseHealth(regenAmount); 
    }
    public void IncreaseHealth(float healAmount)
    {
        if (isDead) return;
        float newHealth=currentHealth + healAmount;
        float maxHealth=entityStats.GetMaxHealth();
        currentHealth = Mathf.Min(newHealth,maxHealth);
        UpdateHealthBar?.Invoke();

    }

    public void ReduceHealth(float damage)
    {
        entityVfx?.PlayOnDamageVfx();
        currentHealth -= damage;
        UpdateHealthBar?.Invoke();
        if (currentHealth < 0)
            Die();
    }
    protected virtual void Die()
    {
        isDead = true;
        entity.EntityDeath();
        dropManager.DropItems();
    }
    private void TakeKnockback(Transform damageDealer, float finalDamage)
    {
        Vector2 knockback = CalculateKnockback(finalDamage, damageDealer);
        float duration = CalculateDuration(finalDamage);
        entity?.ReceiveKnockback(knockback, duration);
    }
    private Vector2 CalculateKnockback(float damage, Transform damageDealer)
    {
        int direction = transform.position.x > damageDealer.position.x ? 1 : -1;
        Vector2 knockback = IsHeavyDamage(damage)?heavyKnockbackpower:knockbackPower;
        knockback.x *= direction;

        return knockback;

    }
    private float CalculateDuration(float damage)=>IsHeavyDamage(damage)?heavyKnockbackDuration:knockbackDuration;
    private bool IsHeavyDamage(float damage) => damage / entityStats.GetMaxHealth() > heavyDamageThreshold;

    public void SetHealthToPercent(float savedHealthPercent)
    {
       currentHealth=entityStats.GetMaxHealth()*savedHealthPercent;
    }
}
