using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum DangoBrawlProType
{
	[OriginalName("MaxHp")]
	MaxHp,
	[OriginalName("Hp")]
	Hp,
	[OriginalName("Cost")]
	Cost,
	[OriginalName("WeaponDamageAddBp")]
	WeaponDamageAddBp,
	[OriginalName("CritDamageAddBp")]
	CritDamageAddBp,
	[OriginalName("EffectDamageAddBp")]
	EffectDamageAddBp,
	[OriginalName("CritRateBp")]
	CritRateBp,
	[OriginalName("Shield")]
	Shield,
	[OriginalName("ShieldAddBp")]
	ShieldAddBp,
	[OriginalName("LifestealBp")]
	LifestealBp,
	[OriginalName("DamageReflectBp")]
	DamageReflectBp,
	[OriginalName("HealBonusBp")]
	HealBonusBp,
	[OriginalName("HasteBp")]
	HasteBp,
	[OriginalName("Lucky")]
	Lucky,
	[OriginalName("ConductStopAddBp")]
	ConductStopAddBp
}
