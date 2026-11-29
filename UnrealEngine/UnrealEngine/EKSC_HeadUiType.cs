using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_HeadUiType")]
public enum EKSC_HeadUiType : byte
{
	Default,
	Player,
	Boss,
	BuffGate,
	TopBoss,
	Digital,
	Marble,
	EKSC_MAX
}
