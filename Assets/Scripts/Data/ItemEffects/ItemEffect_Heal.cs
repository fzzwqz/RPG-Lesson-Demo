using UnityEngine;
[CreateAssetMenu(menuName = "RPG Setup/Item Data/Item effect/Heal effect", fileName = "Item effect data  - heal")]
public class ItemEffect_Heal : ItemEffect_DataSO
{

    [SerializeField] private float healPercent = .1f;
    public override void ExecuteEffect()
    {
        Player player = FindAnyObjectByType<Player>();
        float healAmount =player.stats.GetMaxHealth()*healPercent;
        Debug.Log(healAmount);
        player.health.IncreaseHealth(healAmount);
    }
}
