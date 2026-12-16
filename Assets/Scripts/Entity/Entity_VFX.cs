using UnityEngine;
using System.Collections;
using Unity.Android.Gradle;
public class Entity_VFX : MonoBehaviour
{
    protected SpriteRenderer sr;
    private Entity entity;
    [Header("On Taking Damage VFX")]
    [SerializeField] private Material onDamageMaterial;
    [SerializeField] private float onDamageVfxDuration = .2f;
    private Material originalMaterial;
    private Coroutine onDamageVfxCoroutine;

    [Header("On Doing Damage VFX")]
    [SerializeField] private GameObject hitVfx;
    [SerializeField] private GameObject CritHitVfx;
    [SerializeField] private Color hitVfxColor=Color.white;

    [Header("Element Colors")]
    [SerializeField] private Color chillVfx = Color.cyan;           //Àä¹¥»÷ÑÕÉ«
    [SerializeField] private Color burnVfx = Color.red;
    [SerializeField] private Color electrifyVfx = Color.yellow;
    private Color originalHitVfxColor;
    private void Awake()
    {
        entity=GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMaterial = sr.sharedMaterial;
        originalHitVfxColor = hitVfxColor;  //´æ´¢Ô­À´ÑÕÉ«
    }
    public void PlayOnStatusVfx(float duration,DamageType damageType)
    {
        if (damageType == DamageType.Ice) StartCoroutine(PlayStatusVfxCo(duration, chillVfx));
        if (damageType == DamageType.Fire) StartCoroutine(PlayStatusVfxCo(duration, burnVfx));
        if (damageType == DamageType.Lightning) StartCoroutine(PlayStatusVfxCo(duration,electrifyVfx));
    }
    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMaterial;
    }
    private IEnumerator PlayStatusVfxCo(float duration,Color effectColor)
    {
        float tickIntercal = .5f;
        float timeHasPassed = 0;
        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * .8f;
        bool toggle=false;
        while (timeHasPassed < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;
            yield return new WaitForSeconds(tickIntercal);
            timeHasPassed = timeHasPassed + tickIntercal;
        }
        sr.color = Color.white;
    }
    public void UpdateOnHitColor(DamageType damageType)
    {
        if (damageType == DamageType.Ice) hitVfxColor = chillVfx;
        if(damageType==DamageType.None) hitVfxColor=originalHitVfxColor; 

    }
    public void CreateOnHitVFX(Transform target,bool isCrit)
    {
        GameObject hitPrefab = isCrit ? CritHitVfx : hitVfx;
      GameObject vfx=  Instantiate(hitPrefab,target.position,Quaternion.identity);
        vfx.GetComponentInChildren<SpriteRenderer>().color = hitVfxColor;

        if (entity.facingDir == -1 && isCrit)
            vfx.transform.Rotate(0, 180, 0); 
    }
    public void PlayOnDamageVfx()
    {
        if (onDamageVfxCoroutine != null)
            StopCoroutine(onDamageVfxCoroutine);
            onDamageVfxCoroutine=   StartCoroutine(OnDamageVfxCo());
    }
    private IEnumerator OnDamageVfxCo()
    {
        sr.material = onDamageMaterial;
        yield return new WaitForSeconds(onDamageVfxDuration);
        sr.material=originalMaterial;
    }
    
}
