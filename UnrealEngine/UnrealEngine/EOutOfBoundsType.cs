using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EOutOfBoundsType")]
public enum EOutOfBoundsType : byte
{
	NotOut,
	OutOfBegin,
	OutOfEnd,
	EOutOfBoundsType_MAX
}
