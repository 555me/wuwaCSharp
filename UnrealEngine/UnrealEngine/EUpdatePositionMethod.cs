using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/MovieScene.EUpdatePositionMethod")]
public enum EUpdatePositionMethod : byte
{
	Play,
	Jump,
	Scrub,
	EUpdatePositionMethod_MAX
}
