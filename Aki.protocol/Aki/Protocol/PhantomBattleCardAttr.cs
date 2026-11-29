using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum PhantomBattleCardAttr
{
	[OriginalName("AttackAbility")]
	AttackAbility,
	[OriginalName("LifeAbility")]
	LifeAbility,
	[OriginalName("CostAbility")]
	CostAbility,
	[OriginalName("Crit")]
	Crit,
	[OriginalName("CritDamage")]
	CritDamage,
	[OriginalName("Defence")]
	Defence,
	[OriginalName("FightScore")]
	FightScore,
	[OriginalName("SettleInvincible")]
	SettleInvincible,
	[OriginalName("CardInvincible")]
	CardInvincible,
	[OriginalName("CardSkillCD")]
	CardSkillCd,
	[OriginalName("CardSkillCDMax")]
	CardSkillCdmax,
	[OriginalName("Durable")]
	Durable,
	[OriginalName("DurableMax")]
	DurableMax,
	[OriginalName("CurEffectCount")]
	CurEffectCount,
	[OriginalName("MaxEffectCount")]
	MaxEffectCount
}
