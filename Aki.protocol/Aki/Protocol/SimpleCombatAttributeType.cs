using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum SimpleCombatAttributeType
{
	[OriginalName("KscNone")]
	KscNone = 0,
	[OriginalName("KscLv")]
	KscLv = 1,
	[OriginalName("KscLifeMax")]
	KscLifeMax = 2,
	[OriginalName("KscLife")]
	KscLife = 3,
	[OriginalName("KscShield")]
	KscShield = 4,
	[OriginalName("KscAtk")]
	KscAtk = 7,
	[OriginalName("KscCrit")]
	KscCrit = 8,
	[OriginalName("KscCritDamage")]
	KscCritDamage = 9,
	[OriginalName("KscDef")]
	KscDef = 10,
	[OriginalName("KscAtkChange")]
	KscAtkChange = 11,
	[OriginalName("KscMaxLifeShieldChange")]
	KscMaxLifeShieldChange = 12,
	[OriginalName("KscBaseLife")]
	KscBaseLife = 13,
	[OriginalName("KscCritChange")]
	KscCritChange = 14,
	[OriginalName("KscDamageChange")]
	KscDamageChange = 15,
	[OriginalName("KscDamageReduce")]
	KscDamageReduce = 16,
	[OriginalName("KscDamageLifeSteal")]
	KscDamageLifeSteal = 17,
	[OriginalName("KscHealBase")]
	KscHealBase = 18,
	[OriginalName("KscDamageReduceCollision")]
	KscDamageReduceCollision = 19,
	[OriginalName("KscDamageAbsorptionCount")]
	KscDamageAbsorptionCount = 20,
	[OriginalName("KscDamageChangePhys")]
	KscDamageChangePhys = 21,
	[OriginalName("KscDamageChangeElement1")]
	KscDamageChangeElement1 = 22,
	[OriginalName("KscDamageChangeElement2")]
	KscDamageChangeElement2 = 23,
	[OriginalName("KscDamageChangeElement3")]
	KscDamageChangeElement3 = 24,
	[OriginalName("KscDamageChangeElement4")]
	KscDamageChangeElement4 = 25,
	[OriginalName("KscDamageChangeElement5")]
	KscDamageChangeElement5 = 26,
	[OriginalName("KscDamageChangeElement6")]
	KscDamageChangeElement6 = 27,
	[OriginalName("KscDamageResistancePhys")]
	KscDamageResistancePhys = 28,
	[OriginalName("KscDamageResistanceElement1")]
	KscDamageResistanceElement1 = 29,
	[OriginalName("KscDamageResistanceElement2")]
	KscDamageResistanceElement2 = 30,
	[OriginalName("KscDamageResistanceElement3")]
	KscDamageResistanceElement3 = 31,
	[OriginalName("KscDamageResistanceElement4")]
	KscDamageResistanceElement4 = 32,
	[OriginalName("KscDamageResistanceElement5")]
	KscDamageResistanceElement5 = 33,
	[OriginalName("KscDamageResistanceElement6")]
	KscDamageResistanceElement6 = 34,
	[OriginalName("KscHealChange")]
	KscHealChange = 35,
	[OriginalName("KscHealedChange")]
	KscHealedChange = 36,
	[OriginalName("KscDamageReducePhys")]
	KscDamageReducePhys = 37,
	[OriginalName("KscDamageReduceElement1")]
	KscDamageReduceElement1 = 38,
	[OriginalName("KscDamageReduceElement2")]
	KscDamageReduceElement2 = 39,
	[OriginalName("KscDamageReduceElement3")]
	KscDamageReduceElement3 = 40,
	[OriginalName("KscDamageReduceElement4")]
	KscDamageReduceElement4 = 41,
	[OriginalName("KscDamageReduceElement5")]
	KscDamageReduceElement5 = 42,
	[OriginalName("KscDamageReduceElement6")]
	KscDamageReduceElement6 = 43,
	[OriginalName("KscDamageAmplify1")]
	KscDamageAmplify1 = 44,
	[OriginalName("KscDamageAmplify2")]
	KscDamageAmplify2 = 45,
	[OriginalName("KscIgnoreDefRate")]
	KscIgnoreDefRate = 99,
	[OriginalName("KscIgnoreDamageResistancePhys")]
	KscIgnoreDamageResistancePhys = 100,
	[OriginalName("KscIgnoreDamageResistanceElement1")]
	KscIgnoreDamageResistanceElement1 = 101,
	[OriginalName("KscIgnoreDamageResistanceElement2")]
	KscIgnoreDamageResistanceElement2 = 102,
	[OriginalName("KscIgnoreDamageResistanceElement3")]
	KscIgnoreDamageResistanceElement3 = 103,
	[OriginalName("KscIgnoreDamageResistanceElement4")]
	KscIgnoreDamageResistanceElement4 = 104,
	[OriginalName("KscIgnoreDamageResistanceElement5")]
	KscIgnoreDamageResistanceElement5 = 105,
	[OriginalName("KscIgnoreDamageResistanceElement6")]
	KscIgnoreDamageResistanceElement6 = 106,
	[OriginalName("KscSkillCoolDown")]
	KscSkillCoolDown = 117,
	[OriginalName("KscSkillCoolDownChange")]
	KscSkillCoolDownChange = 118,
	[OriginalName("KscSkillCoolDownChangeMin")]
	KscSkillCoolDownChangeMin = 119,
	[OriginalName("KscCustomProperty1")]
	KscCustomProperty1 = 120,
	[OriginalName("KscCustomProperty2")]
	KscCustomProperty2 = 121,
	[OriginalName("KscCustomProperty3")]
	KscCustomProperty3 = 122,
	[OriginalName("KscCustomProperty4")]
	KscCustomProperty4 = 123,
	[OriginalName("KscCustomProperty5")]
	KscCustomProperty5 = 124,
	[OriginalName("KscCustomProperty6")]
	KscCustomProperty6 = 125,
	[OriginalName("KscCustomProperty7")]
	KscCustomProperty7 = 126,
	[OriginalName("KscCustomProperty8")]
	KscCustomProperty8 = 127,
	[OriginalName("KscCustomProperty9")]
	KscCustomProperty9 = 128,
	[OriginalName("KscCustomProperty10")]
	KscCustomProperty10 = 129,
	[OriginalName("KscCustomProperty11")]
	KscCustomProperty11 = 130,
	[OriginalName("KscCustomProperty12")]
	KscCustomProperty12 = 131,
	[OriginalName("KscCustomProperty13")]
	KscCustomProperty13 = 132,
	[OriginalName("KscCustomProperty14")]
	KscCustomProperty14 = 133,
	[OriginalName("KscCustomProperty15")]
	KscCustomProperty15 = 134,
	[OriginalName("KscCustomProperty16")]
	KscCustomProperty16 = 135,
	[OriginalName("KscCustomProperty17")]
	KscCustomProperty17 = 136,
	[OriginalName("KscCustomProperty18")]
	KscCustomProperty18 = 137,
	[OriginalName("KscCustomProperty19")]
	KscCustomProperty19 = 138,
	[OriginalName("KscCustomProperty20")]
	KscCustomProperty20 = 139,
	[OriginalName("KscCustomProperty21")]
	KscCustomProperty21 = 140,
	[OriginalName("KscCustomProperty22")]
	KscCustomProperty22 = 141,
	[OriginalName("KscCustomProperty23")]
	KscCustomProperty23 = 142,
	[OriginalName("KscCustomProperty24")]
	KscCustomProperty24 = 143,
	[OriginalName("KscCustomProperty25")]
	KscCustomProperty25 = 144,
	[OriginalName("KscCustomProperty26")]
	KscCustomProperty26 = 145,
	[OriginalName("KscCustomProperty27")]
	KscCustomProperty27 = 146,
	[OriginalName("KscCustomProperty28")]
	KscCustomProperty28 = 147,
	[OriginalName("KscCustomProperty29")]
	KscCustomProperty29 = 148,
	[OriginalName("KscCustomProperty30")]
	KscCustomProperty30 = 149,
	[OriginalName("KscCustomProperty31")]
	KscCustomProperty31 = 150,
	[OriginalName("KscCustomProperty32")]
	KscCustomProperty32 = 151,
	[OriginalName("KscCustomProperty33")]
	KscCustomProperty33 = 152,
	[OriginalName("KscCustomProperty34")]
	KscCustomProperty34 = 153,
	[OriginalName("KscCustomProperty35")]
	KscCustomProperty35 = 154,
	[OriginalName("KscCustomProperty36")]
	KscCustomProperty36 = 155,
	[OriginalName("KscCustomProperty37")]
	KscCustomProperty37 = 156,
	[OriginalName("KscCustomProperty38")]
	KscCustomProperty38 = 157,
	[OriginalName("KscCustomProperty39")]
	KscCustomProperty39 = 158,
	[OriginalName("KscCustomProperty40")]
	KscCustomProperty40 = 159,
	[OriginalName("KscCustomProperty41")]
	KscCustomProperty41 = 160,
	[OriginalName("KscCustomProperty42")]
	KscCustomProperty42 = 161,
	[OriginalName("KscCustomProperty43")]
	KscCustomProperty43 = 162,
	[OriginalName("KscCustomProperty44")]
	KscCustomProperty44 = 163,
	[OriginalName("KscCustomProperty45")]
	KscCustomProperty45 = 164,
	[OriginalName("KscCustomProperty46")]
	KscCustomProperty46 = 165,
	[OriginalName("KscCustomProperty47")]
	KscCustomProperty47 = 166,
	[OriginalName("KscCustomProperty48")]
	KscCustomProperty48 = 167,
	[OriginalName("KscCustomProperty49")]
	KscCustomProperty49 = 168,
	[OriginalName("KscCustomProperty50")]
	KscCustomProperty50 = 169,
	[OriginalName("KscCustomProperty51")]
	KscCustomProperty51 = 170,
	[OriginalName("KscCustomProperty52")]
	KscCustomProperty52 = 171,
	[OriginalName("KscCustomProperty53")]
	KscCustomProperty53 = 172,
	[OriginalName("KscCustomProperty54")]
	KscCustomProperty54 = 173,
	[OriginalName("KscCustomProperty55")]
	KscCustomProperty55 = 174,
	[OriginalName("KscCustomProperty56")]
	KscCustomProperty56 = 175,
	[OriginalName("KscCustomProperty57")]
	KscCustomProperty57 = 176,
	[OriginalName("KscCustomProperty58")]
	KscCustomProperty58 = 177,
	[OriginalName("KscCustomProperty59")]
	KscCustomProperty59 = 178,
	[OriginalName("KscCustomProperty60")]
	KscCustomProperty60 = 179,
	[OriginalName("KscCustomProperty61")]
	KscCustomProperty61 = 180,
	[OriginalName("KscCustomProperty62")]
	KscCustomProperty62 = 181,
	[OriginalName("KscCustomProperty63")]
	KscCustomProperty63 = 182,
	[OriginalName("KscCustomProperty64")]
	KscCustomProperty64 = 183,
	[OriginalName("KscCustomProperty65")]
	KscCustomProperty65 = 184,
	[OriginalName("KscCustomProperty66")]
	KscCustomProperty66 = 185,
	[OriginalName("KscCustomProperty67")]
	KscCustomProperty67 = 186,
	[OriginalName("KscCustomProperty68")]
	KscCustomProperty68 = 187,
	[OriginalName("KscCustomProperty69")]
	KscCustomProperty69 = 188,
	[OriginalName("KscCustomProperty70")]
	KscCustomProperty70 = 189,
	[OriginalName("KscMoveSpeed")]
	KscMoveSpeed = 190,
	[OriginalName("KscMoveSpeedAdd")]
	KscMoveSpeedAdd = 191,
	[OriginalName("KscMoveSpeedReduce")]
	KscMoveSpeedReduce = 192,
	[OriginalName("KscAddBuffDuration")]
	KscAddBuffDuration = 199,
	[OriginalName("KscBuffDuration")]
	KscBuffDuration = 200,
	[OriginalName("KscSpecialDamageChange1")]
	KscSpecialDamageChange1 = 201,
	[OriginalName("KscSpecialDamageChange2")]
	KscSpecialDamageChange2 = 202,
	[OriginalName("KscSpecialDamageChange3")]
	KscSpecialDamageChange3 = 203,
	[OriginalName("KscSpecialDamageChange4")]
	KscSpecialDamageChange4 = 204,
	[OriginalName("KscSpecialDamageChange5")]
	KscSpecialDamageChange5 = 205,
	[OriginalName("KscSpecialDamageChange6")]
	KscSpecialDamageChange6 = 206,
	[OriginalName("KscSpecialDamageChange7")]
	KscSpecialDamageChange7 = 207,
	[OriginalName("KscSpecialChange0")]
	KscSpecialChange0 = 210,
	[OriginalName("KscSpecialChange1")]
	KscSpecialChange1 = 211,
	[OriginalName("KscSpecialChange2")]
	KscSpecialChange2 = 212,
	[OriginalName("KscSpecialChange3")]
	KscSpecialChange3 = 213,
	[OriginalName("KscSpecialChange4")]
	KscSpecialChange4 = 214,
	[OriginalName("KscSpecialChange5")]
	KscSpecialChange5 = 215,
	[OriginalName("KscSpecialChange6")]
	KscSpecialChange6 = 216,
	[OriginalName("KscSpecialChange7")]
	KscSpecialChange7 = 217,
	[OriginalName("KscSpecialChange8")]
	KscSpecialChange8 = 218,
	[OriginalName("KscSpecialChange9")]
	KscSpecialChange9 = 219,
	[OriginalName("KscAttackSpeed")]
	KscAttackSpeed = 220,
	[OriginalName("KscAttackSpeedChange")]
	KscAttackSpeedChange = 221,
	[OriginalName("KscAttributeTypeMax")]
	KscAttributeTypeMax = 255
}
