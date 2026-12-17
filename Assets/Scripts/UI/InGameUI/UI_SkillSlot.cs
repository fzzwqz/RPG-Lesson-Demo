using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI_SkillSlot : MonoBehaviour
{
    private UI ui;
    private Image skillIcon;
    private RectTransform rectTransform;
    private Button button;
    private Skill_DataSO skillData;

    public SkillType skillType;

    [SerializeField] private Image cooldownImage;
    [SerializeField] private string inputKeyName;
    [SerializeField] private TextMeshProUGUI inputKeyText;
    [SerializeField] private GameObject conflictSlot;
    private void Awake()
    {
        ui = GetComponentInParent<UI>();
        button = GetComponent<Button>();
        skillIcon = GetComponent<Image>();
        rectTransform= GetComponent<RectTransform>();
    }
    private void OnValidate()
    {
        gameObject.name = "UI_SkillSlot - " + skillType.ToString();
    }
    public void SetupSkillSlot(Skill_DataSO selectedSkill)
    {
        skillData = selectedSkill;
        if (skillIcon == null) skillIcon = GetComponent<Image>();
        Color color= Color.black; color.a = .6f;
        cooldownImage.color = color;
        inputKeyText.text = inputKeyName;
        skillIcon.sprite = selectedSkill.icon;
        if(conflictSlot!=null)  conflictSlot.SetActive(false);
    }
    public void StartCooldown(float cooldown)
    {
        cooldownImage.fillAmount = 1f;
        StartCoroutine(CooldownCo(cooldown));
    }
    public void ResetCoolDown() => cooldownImage.fillAmount = 0;
    private IEnumerator CooldownCo(float duration)
    {
        float timePassed = 0;
        while (timePassed < duration)
        {
            timePassed += Time.deltaTime;
            cooldownImage.fillAmount = 1f - timePassed / duration;
            yield return null;
        }
        cooldownImage.fillAmount = 0f;
    }
}
