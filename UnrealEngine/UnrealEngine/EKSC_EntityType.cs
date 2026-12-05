using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_EntityType")]
public enum EKSC_EntityType : byte
{
	Default,
	Player,
	Monster,
	EliteMonster,
	Boss,
	SceneItem,
	EKSC_MAX
}
