using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlBattleAction : IDangoBrawlBattleAction
{
	public int TimeMs { get; set; }

	public int ActionGroupUid { get; set; }

	public DangoBrawlFightActionSkillCastInfo? SkillCast { get; set; }

	public DangoBrawlFightActionFatigueDamageInfo? FatigueDamage { get; set; }

	public DangoBrawlFightActionBuffChangeInfo? BuffChange { get; set; }

	public DangoBrawlFightActionBuffRemoveInfo? BuffRemove { get; set; }

	public DangoBrawlFightActionAttrChangeInfo? AttrChange { get; set; }

	public DangoBrawlFightActionDeathInfo? Death { get; set; }

	public DangoBrawlFightActionBuffTickInfo? BuffTick { get; set; }

	public DangoBrawlFightActionHealInfo? Heal { get; set; }

	public DangoBrawlFightActionReflectDamageInfo? ReflectDamage { get; set; }

	public DangoBrawlFightActionWeaponStopInfo? WeaponStop { get; set; }

	public DangoBrawlFightActionShieldAddInfo? ShieldAdd { get; set; }

	public DangoBrawlFightActionLifestealInfo? Lifesteal { get; set; }

	public DangoBrawlFightActionEffectShowInfo? EffectShow { get; set; }

	public DangoBrawlFightActionInitWeaponCdInfo? InitWeaponCd { get; set; }
}
