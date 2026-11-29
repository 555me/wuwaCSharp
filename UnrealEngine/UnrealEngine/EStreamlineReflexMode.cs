using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/StreamlineReflexBlueprint.EStreamlineReflexMode")]
public enum EStreamlineReflexMode : byte
{
	Off = 0,
	Enabled = 1,
	Boost = 3,
	EStreamlineReflexMode_MAX = 4
}
