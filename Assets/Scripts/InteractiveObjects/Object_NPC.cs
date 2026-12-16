using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Object_NPC : MonoBehaviour
{
    protected Transform player;
    protected UI ui;

    [SerializeField] private GameObject interactToolTip;
    [SerializeField] private Transform npc;

    [Header("Floaty Tooltip")]
    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private float floatRange = .1f;
    private Vector3 startPosition;

    private bool facingRight = true;
    protected virtual void Awake()
    {
        ui = FindFirstObjectByType<UI>();
        startPosition=interactToolTip.transform.position;
        interactToolTip.SetActive(false);
    }
    protected virtual void Update()
    {
        HandleToolTip();
        HandleNpcFlip();
    }
    private void HandleToolTip()
    {
        if (interactToolTip.activeSelf)
        {
            float yOffset = Mathf.Sin(Time.time * floatSpeed) * floatRange;
            interactToolTip.transform.position = startPosition + new Vector3(0, yOffset);
        }
    }
    private void HandleNpcFlip()
    {
        if (player == null || npc == null) return;
        if (npc.position.x > player.position.x && facingRight)
        {
            npc.transform.Rotate(0, 180, 0);
            facingRight = false;
        }
        else if(npc.position.x<player.position.x&&facingRight==false)
        {
            npc.transform.Rotate(0, 180, 0);
            facingRight = true;
        }
    }
    protected virtual void OnTriggerEnter2D(Collider2D collision)
    {
        player = collision.transform;
        interactToolTip.SetActive(true);
    }
    protected virtual void OnTriggerExit2D(Collider2D collision)
    {
        interactToolTip.SetActive(false);
    }
}
