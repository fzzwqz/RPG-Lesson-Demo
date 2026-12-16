using UnityEngine;

public class Object_Blacksmith : Object_NPC,IInteractable
{
    private Animator anim;
    private Inventory_Player inventory;
    private Inventory_Storage storage;
    public void Interact()
    {
        ui.storageUI.SetupStorageUI(storage);
        ui.craftUI.SetupCraftUI(storage);

        ui.OpenStroageUI(true);
    }

    protected  override void Awake()
    {
        base.Awake();
        anim = GetComponentInChildren<Animator>();
        anim.SetBool("isBlacksmith", true);
        storage = GetComponent<Inventory_Storage>();
    }
    protected override void OnTriggerEnter2D(Collider2D collision)
    {
        base.OnTriggerEnter2D(collision);
        inventory = player.GetComponent<Inventory_Player>();
        storage.SetInventory(inventory);        //自身库存需要持有玩家的引用才能交互物品
    }
    protected override void OnTriggerExit2D(Collider2D collision)
    {
        base.OnTriggerExit2D(collision);
        ui.HideAllTooltips();
        ui.OpenStroageUI(false);
    }
}
