using System;
using UnityEngine;

public class SkillObject_Shard : SkillObject_Base
{
    [SerializeField] private GameObject vfxPrefab;
    public void SetupShard(float detinaionTime)
    {
        Invoke(nameof(Explode), detinaionTime);
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.GetComponent <Enemy>()== null) return;
        Explode();
    }
    
    private void Explode()
    {
        DamageEnemiesInRadius(transform, checkRadius);
        Instantiate(vfxPrefab,transform.position,Quaternion.identity);
        Destroy(gameObject);
    }
}
