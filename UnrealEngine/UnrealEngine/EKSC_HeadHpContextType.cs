using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_HeadHpContextType")]
public enum EKSC_HeadHpContextType : byte
{
	Add,
	Update,
	Remove,
	EKSC_MAX
}
