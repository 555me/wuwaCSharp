using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroSimpleCombat.EKSC_Faction")]
public enum EKSC_Faction : byte
{
	Faction0 = 0,
	Faction1 = 1,
	Faction2 = 2,
	Faction3 = 4,
	Faction4 = 8,
	Faction5 = 16,
	Faction6 = 32,
	Faction7 = 64,
	Faction8 = 128,
	EKSC_MAX = 129
}
