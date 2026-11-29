using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EWindSourceType")]
public enum EWindSourceType : byte
{
	Directional,
	Point,
	EWindSourceType_MAX
}
