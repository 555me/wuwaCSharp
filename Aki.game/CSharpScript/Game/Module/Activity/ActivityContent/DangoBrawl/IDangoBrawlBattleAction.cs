using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public interface IDangoBrawlBattleAction
{
	int TimeMs { get; set; }

	int ActionGroupUid { get; set; }

	DangoBrawlFightActionSkillCastInfo? SkillCast { get; set; }

	DangoBrawlFightActionFatigueDamageInfo? FatigueDamage { get; set; }

	DangoBrawlFightActionBuffChangeInfo? BuffChange { get; set; }

	DangoBrawlFightActionBuffRemoveInfo? BuffRemove { get; set; }

	DangoBrawlFightActionAttrChangeInfo? AttrChange { get; set; }

	DangoBrawlFightActionDeathInfo? Death { get; set; }

	DangoBrawlFightActionBuffTickInfo? BuffTick { get; set; }

	DangoBrawlFightActionHealInfo? Heal { get; set; }

	DangoBrawlFightActionReflectDamageInfo? ReflectDamage { get; set; }

	DangoBrawlFightActionWeaponStopInfo? WeaponStop { get; set; }

	DangoBrawlFightActionShieldAddInfo? ShieldAdd { get; set; }

	DangoBrawlFightActionLifestealInfo? Lifesteal { get; set; }

	DangoBrawlFightActionEffectShowInfo? EffectShow { get; set; }

	DangoBrawlFightActionInitWeaponCdInfo? InitWeaponCd { get; set; }
}
