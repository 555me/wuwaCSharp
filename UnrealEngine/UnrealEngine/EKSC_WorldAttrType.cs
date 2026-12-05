using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_WorldAttrType")]
public enum EKSC_WorldAttrType : byte
{
	EAttributeType_None,
	WorldKillZ,
	Gold,
	Wave,
	WorldSpeed,
	WorldSpeedChange,
	BattleStage,
	Combo,
	DotBuff,
	GoldGrowth,
	EKSC_MAX
}
