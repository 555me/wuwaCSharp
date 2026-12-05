using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ERemoveEntityType
{
	[OriginalName("RemoveTypeForce")]
	RemoveTypeForce,
	[OriginalName("HpIsZero")]
	HpIsZero,
	[OriginalName("Destructible")]
	Destructible,
	[OriginalName("RemoveTypeNormal")]
	RemoveTypeNormal,
	[OriginalName("RemoveTypeCapture")]
	RemoveTypeCapture,
	[OriginalName("RemoveTypeTreasureBox")]
	RemoveTypeTreasureBox,
	[OriginalName("RemoveTypeDrop")]
	RemoveTypeDrop,
	[OriginalName("MonsterBoom")]
	MonsterBoom,
	[OriginalName("RemoveTypeResetByModeChange")]
	RemoveTypeResetByModeChange,
	[OriginalName("RemoveTypSimpleCombat")]
	RemoveTypSimpleCombat,
	[OriginalName("RbBlockDestroyed")]
	RbBlockDestroyed,
	[OriginalName("AllRoleDying")]
	AllRoleDying,
	[OriginalName("DyingTimeOut")]
	DyingTimeOut
}
