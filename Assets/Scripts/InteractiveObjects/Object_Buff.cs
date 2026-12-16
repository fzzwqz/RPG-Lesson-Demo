using System.Collections;
using UnityEngine;
[System.Serializable]

public class Object_Buff : MonoBehaviour
{
    private Player_Stats statsToModify;
    [Header("Buff details")]
    [SerializeField] private BuffEffectData[] buffs;
    [SerializeField] private string buffName;
    [SerializeField] private float buffDuration = 4;

    [Header("Floaty movement")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatRange = .1f;
    private Vector3 startPosition;
    private void Awake()
    {
        startPosition = this.transform.position;
    }
    void Update()
    {
        float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
        this.transform.position = startPosition + new Vector3(0, yOffset);
    }
    private void OnTriggerEnter2D(Collider2D collision) 
    {
        statsToModify = collision.GetComponent<Player_Stats>();
        if(statsToModify.CanApplyBuffOf(buffName))
        {
            statsToModify.ApplyBuff(buffs, buffDuration, buffName);
            Destroy(this.gameObject);
        }

    }
 
}
