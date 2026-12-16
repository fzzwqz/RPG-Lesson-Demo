
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private GameObject[] uiElements;
    public bool alternativeInput { get; private set; }
    private PlayerInputSet input;

    public UI_SkillToolTip skillToolTip { get; private set; }
    public UI_ItemToolTip itemToolTip { get; private set; }
    public UI_SkillTree skillTreeUI { get; private set; }
    public UI_Inventory inventoryUI { get; private set; }
    public UI_Storage storageUI { get; private set; }
    public UI_Craft craftUI { get; private set; }
    public UI_Merchant merchantUI { get; private set; }
    public UI_InGame inGameUI { get; private set; }
    public UI_Options optionsUI { get; private set; }
    private bool skillTreeEnabled;
    private bool inventoryEnabled;
    private void Awake()
    {
        itemToolTip = GetComponentInChildren<UI_ItemToolTip>();
        skillToolTip = GetComponentInChildren<UI_SkillToolTip>();

        skillTreeUI = GetComponentInChildren<UI_SkillTree>(true);
        inventoryUI = GetComponentInChildren<UI_Inventory>(true);
        storageUI = GetComponentInChildren<UI_Storage>(true);
        craftUI = GetComponentInChildren<UI_Craft>(true);
        merchantUI = GetComponentInChildren<UI_Merchant>(true);
        inGameUI = GetComponentInChildren<UI_InGame>(true);
        optionsUI = GetComponentInChildren<UI_Options>(true);
        skillTreeEnabled = skillTreeUI.gameObject.activeSelf;
        inventoryEnabled = inventoryUI.gameObject.activeSelf;
    }
    private void Start()
    {
        skillTreeUI.UnlockDefaultSkills();
    }
    public void OpenOptionsUI()
    {
        foreach(var element in uiElements)
            element.gameObject.SetActive(false);
        HideAllTooltips();
        optionsUI.gameObject.SetActive(true);
        StopPlayerControls(true);
    }
    public void SwitchToInGameUI()
    {
        foreach(var element in uiElements)
            element.gameObject.SetActive(false);
        inGameUI.gameObject.SetActive(true);
        HideAllTooltips();
        StopPlayerControls(false);

        skillTreeEnabled = false;
        inventoryEnabled = false;

    }
    public void SetupControlsUI(PlayerInputSet inpuptSet)
    {
        input = inpuptSet;
        input.UI.SkillTreeUI.performed += ctx => ToggleSkillTreeUI();
        input.UI.InventoryUI.performed += ctx => ToggleInventoryUI();
        input.UI.AlternativeInput.performed += ctx => alternativeInput = true;
        input.UI.AlternativeInput.canceled += ctx => alternativeInput = false;
        input.UI.OptionsUI.performed += ctx =>
        {
            foreach(var element in uiElements)
            {
                if(element.activeSelf)
                {
                    Time.timeScale = 1;
                    SwitchToInGameUI();
                    return;
                }
            }
            Time.timeScale = 0;
            OpenOptionsUI();
        };
    }
    private void StopPlayerControls(bool stopControls)
    {
        if (stopControls)
            input.Player.Disable();
        else
            input.Player.Enable();
    }
    private void StopPlayerControlsIfNeeded()
    {
        foreach(var element in uiElements)
        {
            if(element.activeSelf)
            {
                StopPlayerControls(true);
                return;
            }
        }
        StopPlayerControls(false);
    }
    public void ToggleSkillTreeUI()
    {
        skillTreeUI.transform.SetAsLastSibling();
        SetTooltipsAsLastSibling();
        skillTreeEnabled = !skillTreeEnabled;
        skillTreeUI.gameObject.SetActive(skillTreeEnabled);
        HideAllTooltips();
        skillToolTip.ShowToolTip(false, null);
        StopPlayerControls(skillTreeEnabled);
        StopPlayerControlsIfNeeded();
    }
    public void ToggleInventoryUI()
    {
        inventoryUI.transform.SetAsLastSibling();
        SetTooltipsAsLastSibling ();
        inventoryEnabled = !inventoryEnabled;
        inventoryUI.gameObject.SetActive(inventoryEnabled);
       HideAllTooltips();

        StopPlayerControls(inventoryEnabled);
        StopPlayerControlsIfNeeded();
    }
    public void OpenStroageUI(bool openStroageUI)
    {
        storageUI.gameObject.SetActive(openStroageUI);
        StopPlayerControls(openStroageUI);
        if (openStroageUI == false)
        {
            craftUI.gameObject.SetActive(false);
            HideAllTooltips();
        }
    }
    public void OpenMerchantUI(bool openMerchantUI)
    {
        merchantUI.gameObject.SetActive(openMerchantUI);
        StopPlayerControls(openMerchantUI);
        if (openMerchantUI == false) HideAllTooltips();
    }
    public void HideAllTooltips()
    {
        skillToolTip.ShowToolTip(false, null);
        itemToolTip.ShowToolTip(false, null);
    }
    private void SetTooltipsAsLastSibling()
    {
        itemToolTip.transform.SetAsLastSibling();
        skillToolTip.transform.SetAsLastSibling();
    }
}
