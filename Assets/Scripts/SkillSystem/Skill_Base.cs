using Unity.Android.Types;
using UnityEngine;

public class Skill_Base : MonoBehaviour
{
    public Player_SkillManager skillMannager {  get; private set; }

    public Player player { get; private set; }

    [Header("General details")]
    [SerializeField] private float cooldown;
    [SerializeField]protected SkillType skillType;
    [SerializeField] protected SkillUpgradeType upgradeType;
    private float lastTimeUsed;
    protected virtual void Awake()
    {
        lastTimeUsed -= cooldown;
        player = GetComponentInParent<Player>();
        skillMannager = GetComponentInParent<Player_SkillManager>();
    }
    public void SetSkillUpgrade(Skill_DataSO skillData)
    {
        UpgradeData upgrade = skillData.upgradeData;
        upgradeType = upgrade.upgradeType;
        cooldown = upgrade.cooldown;

        GetHudSlot()?.SetupSkillSlot(skillData);   //相当于两个子树的叶子节点相连了
        ResetCoolDown();
    }
    public bool CanUseSkill()
    {
        if (OnCooldown()) return false;


        return true;
    }
    protected bool Unlocked(SkillUpgradeType upgrade) => upgradeType == upgrade;
    private bool OnCooldown() => Time.time < cooldown + lastTimeUsed;//冷却时间

    public void SetSkillOnCooldown()
    {
        GetHudSlot()?.StartCooldown(cooldown);
        lastTimeUsed = Time.time;
    }
    public void ResetCooldownBy(float cooldownReduction) => lastTimeUsed -= cooldownReduction;
    public void ResetCoolDown()
    {
        GetHudSlot()?.ResetCoolDown();
        lastTimeUsed = Time.time - cooldown;
    }
    private UI_SkillSlot GetHudSlot()
    {
        if (player == null || player.ui == null || player.ui.inGameUI == null)
            return null;
        return player.ui.inGameUI.GetSkillSlot(skillType);
    }
    public SkillUpgradeType GetUpgrade() => upgradeType;
    public SkillType GetSkillType()=> skillType;

}
