using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EAttributeType
{
	[OriginalName("EAttributeType_None")]
	None = 0,
	[OriginalName("Lv")]
	Lv = 1,
	[OriginalName("LifeMax")]
	LifeMax = 2,
	[OriginalName("Life")]
	Life = 3,
	[OriginalName("Sheild")]
	Sheild = 4,
	[OriginalName("SheildDamageChange")]
	SheildDamageChange = 5,
	[OriginalName("SheildDamageReduce")]
	SheildDamageReduce = 6,
	[OriginalName("Atk")]
	Atk = 7,
	[OriginalName("Crit")]
	Crit = 8,
	[OriginalName("CritDamage")]
	CritDamage = 9,
	[OriginalName("Def")]
	Def = 10,
	[OriginalName("EnergyEfficiency")]
	EnergyEfficiency = 11,
	[OriginalName("CdReduse")]
	CdReduse = 12,
	[OriginalName("ElementEfficiency")]
	ElementEfficiency = 13,
	[OriginalName("DamageChangeNormalSkill")]
	DamageChangeNormalSkill = 14,
	[OriginalName("DamageChange")]
	DamageChange = 15,
	[OriginalName("DamageReduce")]
	DamageReduce = 16,
	[OriginalName("DamageChangeAuto")]
	DamageChangeAuto = 17,
	[OriginalName("DamageChangeCast")]
	DamageChangeCast = 18,
	[OriginalName("DamageChangeUltra")]
	DamageChangeUltra = 19,
	[OriginalName("DamageChangeQte")]
	DamageChangeQte = 20,
	[OriginalName("DamageChangePhys")]
	DamageChangePhys = 21,
	[OriginalName("DamageChangeElement1")]
	DamageChangeElement1 = 22,
	[OriginalName("DamageChangeElement2")]
	DamageChangeElement2 = 23,
	[OriginalName("DamageChangeElement3")]
	DamageChangeElement3 = 24,
	[OriginalName("DamageChangeElement4")]
	DamageChangeElement4 = 25,
	[OriginalName("DamageChangeElement5")]
	DamageChangeElement5 = 26,
	[OriginalName("DamageChangeElement6")]
	DamageChangeElement6 = 27,
	[OriginalName("DamageResistancePhys")]
	DamageResistancePhys = 28,
	[OriginalName("DamageResistanceElement1")]
	DamageResistanceElement1 = 29,
	[OriginalName("DamageResistanceElement2")]
	DamageResistanceElement2 = 30,
	[OriginalName("DamageResistanceElement3")]
	DamageResistanceElement3 = 31,
	[OriginalName("DamageResistanceElement4")]
	DamageResistanceElement4 = 32,
	[OriginalName("DamageResistanceElement5")]
	DamageResistanceElement5 = 33,
	[OriginalName("DamageResistanceElement6")]
	DamageResistanceElement6 = 34,
	[OriginalName("HealChange")]
	HealChange = 35,
	[OriginalName("HealedChange")]
	HealedChange = 36,
	[OriginalName("DamageReducePhys")]
	DamageReducePhys = 37,
	[OriginalName("DamageReduceElement1")]
	DamageReduceElement1 = 38,
	[OriginalName("DamageReduceElement2")]
	DamageReduceElement2 = 39,
	[OriginalName("DamageReduceElement3")]
	DamageReduceElement3 = 40,
	[OriginalName("DamageReduceElement4")]
	DamageReduceElement4 = 41,
	[OriginalName("DamageReduceElement5")]
	DamageReduceElement5 = 42,
	[OriginalName("DamageReduceElement6")]
	DamageReduceElement6 = 43,
	[OriginalName("SpecialEnergy5Max")]
	SpecialEnergy5Max = 44,
	[OriginalName("SpecialEnergy5")]
	SpecialEnergy5 = 45,
	[OriginalName("ReactionChange3")]
	ReactionChange3 = 46,
	[OriginalName("ReactionChange4")]
	ReactionChange4 = 47,
	[OriginalName("ReactionChange5")]
	ReactionChange5 = 48,
	[OriginalName("ReactionChange6")]
	ReactionChange6 = 49,
	[OriginalName("ReactionChange7")]
	ReactionChange7 = 50,
	[OriginalName("ReactionChange8")]
	ReactionChange8 = 51,
	[OriginalName("ReactionChange9")]
	ReactionChange9 = 52,
	[OriginalName("ReactionChange10")]
	ReactionChange10 = 53,
	[OriginalName("ReactionChange11")]
	ReactionChange11 = 54,
	[OriginalName("ReactionChange12")]
	ReactionChange12 = 55,
	[OriginalName("ReactionChange13")]
	ReactionChange13 = 56,
	[OriginalName("ReactionChange14")]
	ReactionChange14 = 57,
	[OriginalName("ReactionChange15")]
	ReactionChange15 = 58,
	[OriginalName("EnergyMax")]
	EnergyMax = 59,
	[OriginalName("Energy")]
	Energy = 60,
	[OriginalName("SpecialEnergy1Max")]
	SpecialEnergy1Max = 61,
	[OriginalName("SpecialEnergy1")]
	SpecialEnergy1 = 62,
	[OriginalName("SpecialEnergy2Max")]
	SpecialEnergy2Max = 63,
	[OriginalName("SpecialEnergy2")]
	SpecialEnergy2 = 64,
	[OriginalName("SpecialEnergy3Max")]
	SpecialEnergy3Max = 65,
	[OriginalName("SpecialEnergy3")]
	SpecialEnergy3 = 66,
	[OriginalName("SpecialEnergy4Max")]
	SpecialEnergy4Max = 67,
	[OriginalName("SpecialEnergy4")]
	SpecialEnergy4 = 68,
	[OriginalName("StrengthMax")]
	StrengthMax = 69,
	[OriginalName("Strength")]
	Strength = 70,
	[OriginalName("StrengthRecover")]
	StrengthRecover = 71,
	[OriginalName("StrengthPunishTime")]
	StrengthPunishTime = 72,
	[OriginalName("StrengthRun")]
	StrengthRun = 73,
	[OriginalName("StrengthSwim")]
	StrengthSwim = 74,
	[OriginalName("StrengthFastSwim")]
	StrengthFastSwim = 75,
	[OriginalName("ElementEnergyMax")]
	ElementEnergyMax = 76,
	[OriginalName("ElementEnergy")]
	ElementEnergy = 77,
	[OriginalName("HardnessMax")]
	HardnessMax = 78,
	[OriginalName("Hardness")]
	Hardness = 79,
	[OriginalName("HardnessRecover")]
	HardnessRecover = 80,
	[OriginalName("HardnessPunishTime")]
	HardnessPunishTime = 81,
	[OriginalName("HardnessChange")]
	HardnessChange = 82,
	[OriginalName("HardnessReduce")]
	HardnessReduce = 83,
	[OriginalName("ToughMax")]
	ToughMax = 84,
	[OriginalName("Tough")]
	Tough = 85,
	[OriginalName("ToughRecover")]
	ToughRecover = 86,
	[OriginalName("ToughChange")]
	ToughChange = 87,
	[OriginalName("ToughReduce")]
	ToughReduce = 88,
	[OriginalName("ElementPower1")]
	ElementPower1 = 89,
	[OriginalName("ElementPower2")]
	ElementPower2 = 90,
	[OriginalName("ElementPower3")]
	ElementPower3 = 91,
	[OriginalName("ElementPower4")]
	ElementPower4 = 92,
	[OriginalName("ElementPower5")]
	ElementPower5 = 93,
	[OriginalName("ElementPower6")]
	ElementPower6 = 94,
	[OriginalName("SpecialDamageChange")]
	SpecialDamageChange = 95,
	[OriginalName("StrengthFastClimbCost")]
	StrengthFastClimbCost = 96,
	[OriginalName("ElementPropertyType")]
	ElementPropertyType = 97,
	[OriginalName("WeakTime")]
	WeakTime = 98,
	[OriginalName("IgnoreDefRate")]
	IgnoreDefRate = 99,
	[OriginalName("IgnoreDamageResistancePhys")]
	IgnoreDamageResistancePhys = 100,
	[OriginalName("IgnoreDamageResistanceElement1")]
	IgnoreDamageResistanceElement1 = 101,
	[OriginalName("IgnoreDamageResistanceElement2")]
	IgnoreDamageResistanceElement2 = 102,
	[OriginalName("IgnoreDamageResistanceElement3")]
	IgnoreDamageResistanceElement3 = 103,
	[OriginalName("IgnoreDamageResistanceElement4")]
	IgnoreDamageResistanceElement4 = 104,
	[OriginalName("IgnoreDamageResistanceElement5")]
	IgnoreDamageResistanceElement5 = 105,
	[OriginalName("IgnoreDamageResistanceElement6")]
	IgnoreDamageResistanceElement6 = 106,
	[OriginalName("SkillToughRatio")]
	SkillToughRatio = 107,
	[OriginalName("StrengthClimbJump")]
	StrengthClimbJump = 108,
	[OriginalName("StrengthGliding")]
	StrengthGliding = 109,
	[OriginalName("Mass")]
	Mass = 110,
	[OriginalName("BrakingFrictionFactor")]
	BrakingFrictionFactor = 111,
	[OriginalName("GravityScale")]
	GravityScale = 112,
	[OriginalName("SpeedRatio")]
	SpeedRatio = 113,
	[OriginalName("DamageChangePhantom")]
	DamageChangePhantom = 114,
	[OriginalName("AutoAttackSpeed")]
	AutoAttackSpeed = 115,
	[OriginalName("CastAttackSpeed")]
	CastAttackSpeed = 116,
	[OriginalName("StatusBuildUp1Max")]
	StatusBuildUp1Max = 117,
	[OriginalName("StatusBuildUp1")]
	StatusBuildUp1 = 118,
	[OriginalName("StatusBuildUp2Max")]
	StatusBuildUp2Max = 119,
	[OriginalName("StatusBuildUp2")]
	StatusBuildUp2 = 120,
	[OriginalName("StatusBuildUp3Max")]
	StatusBuildUp3Max = 121,
	[OriginalName("StatusBuildUp3")]
	StatusBuildUp3 = 122,
	[OriginalName("StatusBuildUp4Max")]
	StatusBuildUp4Max = 123,
	[OriginalName("StatusBuildUp4")]
	StatusBuildUp4 = 124,
	[OriginalName("StatusBuildUp5Max")]
	StatusBuildUp5Max = 125,
	[OriginalName("StatusBuildUp5")]
	StatusBuildUp5 = 126,
	[OriginalName("RageMax")]
	RageMax = 127,
	[OriginalName("Rage")]
	Rage = 128,
	[OriginalName("RageRecover")]
	RageRecover = 129,
	[OriginalName("RagePunishTime")]
	RagePunishTime = 130,
	[OriginalName("RageChange")]
	RageChange = 131,
	[OriginalName("RageReduce")]
	RageReduce = 132,
	[OriginalName("ToughRecoverDelayTime")]
	ToughRecoverDelayTime = 133,
	[OriginalName("Jump")]
	Jump = 134,
	[OriginalName("ParalysisTimeMax")]
	ParalysisTimeMax = 135,
	[OriginalName("ParalysisTime")]
	ParalysisTime = 136,
	[OriginalName("ParalysisTimeRecover")]
	ParalysisTimeRecover = 137,
	[OriginalName("WeaknessBuildUp")]
	WeaknessBuildUp = 138,
	[OriginalName("WeaknessBuildUpMax")]
	WeaknessBuildUpMax = 139,
	[OriginalName("WeaknessTotalBonus")]
	WeaknessTotalBonus = 140,
	[OriginalName("BreakWeaknessRatio")]
	BreakWeaknessRatio = 141,
	[OriginalName("WeaknessMastery")]
	WeaknessMastery = 142,
	[OriginalName("RealDamageReduce")]
	RealDamageReduce = 143,
	[OriginalName("DamageChangeAir")]
	DamageChangeAir = 144,
	[OriginalName("DamageChangeDodgeCounter")]
	DamageChangeDodgeCounter = 145,
	[OriginalName("ServerSpecialEnergy1Max")]
	ServerSpecialEnergy1Max = 146,
	[OriginalName("ServerSpecialEnergy1")]
	ServerSpecialEnergy1 = 147,
	[OriginalName("NormalMax")]
	NormalMax = 148,
	[OriginalName("AbnormalBase")]
	AbnormalBase = 400,
	[OriginalName("AbnormalAtkIce")]
	AbnormalAtkIce = 401,
	[OriginalName("AbnormalAtkFire")]
	AbnormalAtkFire = 402,
	[OriginalName("AbnormalAtkThunder")]
	AbnormalAtkThunder = 403,
	[OriginalName("AbnormalAtkWind")]
	AbnormalAtkWind = 404,
	[OriginalName("AbnormalAtkLight")]
	AbnormalAtkLight = 405,
	[OriginalName("AbnormalAtkDark")]
	AbnormalAtkDark = 406,
	[OriginalName("AbnormalCurIce")]
	AbnormalCurIce = 407,
	[OriginalName("AbnormalCurFire")]
	AbnormalCurFire = 408,
	[OriginalName("AbnormalCurThunder")]
	AbnormalCurThunder = 409,
	[OriginalName("AbnormalCurWind")]
	AbnormalCurWind = 410,
	[OriginalName("AbnormalCurLight")]
	AbnormalCurLight = 411,
	[OriginalName("AbnormalCurDark")]
	AbnormalCurDark = 412,
	[OriginalName("AbnormalMaxIce")]
	AbnormalMaxIce = 413,
	[OriginalName("AbnormalMaxFire")]
	AbnormalMaxFire = 414,
	[OriginalName("AbnormalMaxThunder")]
	AbnormalMaxThunder = 415,
	[OriginalName("AbnormalMaxWind")]
	AbnormalMaxWind = 416,
	[OriginalName("AbnormalMaxLight")]
	AbnormalMaxLight = 417,
	[OriginalName("AbnormalMaxDark")]
	AbnormalMaxDark = 418,
	[OriginalName("AbnormalResistIce")]
	AbnormalResistIce = 419,
	[OriginalName("AbnormalResistFire")]
	AbnormalResistFire = 420,
	[OriginalName("AbnormalResistThunder")]
	AbnormalResistThunder = 421,
	[OriginalName("AbnormalResistWind")]
	AbnormalResistWind = 422,
	[OriginalName("AbnormalResistLight")]
	AbnormalResistLight = 423,
	[OriginalName("AbnormalResistDark")]
	AbnormalResistDark = 424,
	[OriginalName("AbnormalRecoverIce")]
	AbnormalRecoverIce = 425,
	[OriginalName("AbnormalRecoverFire")]
	AbnormalRecoverFire = 426,
	[OriginalName("AbnormalRecoverThunder")]
	AbnormalRecoverThunder = 427,
	[OriginalName("AbnormalRecoverWind")]
	AbnormalRecoverWind = 428,
	[OriginalName("AbnormalRecoverLight")]
	AbnormalRecoverLight = 429,
	[OriginalName("AbnormalRecoverDark")]
	AbnormalRecoverDark = 430,
	[OriginalName("AbnormalEfficiency")]
	AbnormalEfficiency = 431,
	[OriginalName("AbnormalRate")]
	AbnormalRate = 432,
	[OriginalName("AbnormalSegMax")]
	AbnormalSegMax = 433,
	[OriginalName("DarkTideBase")]
	DarkTideBase = 500,
	[OriginalName("DarkTideAtkElement1")]
	DarkTideAtkElement1 = 501,
	[OriginalName("DarkTideAtkElement2")]
	DarkTideAtkElement2 = 502,
	[OriginalName("DarkTideAtkElement3")]
	DarkTideAtkElement3 = 503,
	[OriginalName("DarkTideAtkElement4")]
	DarkTideAtkElement4 = 504,
	[OriginalName("DarkTideAtkElement5")]
	DarkTideAtkElement5 = 505,
	[OriginalName("DarkTideAtkElement6")]
	DarkTideAtkElement6 = 506,
	[OriginalName("DyingProp")]
	DyingProp = 507,
	[OriginalName("DyingPropMax")]
	DyingPropMax = 508,
	[OriginalName("DyingPropRecover")]
	DyingPropRecover = 509,
	[OriginalName("DeadTimeout")]
	DeadTimeout = 510,
	[OriginalName("DeadTimeoutMax")]
	DeadTimeoutMax = 511,
	[OriginalName("DeadTimeoutRecover")]
	DeadTimeoutRecover = 512,
	[OriginalName("DarkTideMax")]
	DarkTideMax = 513,
	[OriginalName("EAttributeType_MAX")]
	Max = 514
}
