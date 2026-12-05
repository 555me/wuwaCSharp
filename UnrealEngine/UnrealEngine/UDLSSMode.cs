using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/DLSSBlueprint.UDLSSMode")]
public enum UDLSSMode : byte
{
	Off,
	Auto,
	DLAA,
	UltraQuality,
	Quality,
	Balanced,
	Performance,
	UltraPerformance,
	UDLSSMode_MAX
}
