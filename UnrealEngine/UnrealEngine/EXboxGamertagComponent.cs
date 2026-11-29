using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroUtility.EXboxGamertagComponent")]
public enum EXboxGamertagComponent : byte
{
	Modern,
	ModernSuffix,
	UniqueModern,
	Classic,
	EXboxGamertagComponent_MAX
}
