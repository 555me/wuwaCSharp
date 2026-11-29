using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/StreamlineDLSSGBlueprint.EStreamlineDLSSGMode")]
public enum EStreamlineDLSSGMode : byte
{
	Off = 0,
	Auto = 251,
	On2X = 17,
	On3X = 23,
	On4X = 31,
	On5X = 37,
	On6X = 59,
	EStreamlineDLSSGMode_MAX = 252
}
