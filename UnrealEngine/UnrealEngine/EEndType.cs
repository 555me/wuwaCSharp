using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMath.EEndType")]
public enum EEndType : byte
{
	Polygon,
	Joined,
	Butt,
	Square,
	Round,
	EEndType_MAX
}
