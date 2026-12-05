using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EWindowMode")]
public enum EWindowMode
{
	Fullscreen,
	WindowedFullscreen,
	Windowed,
	EWindowMode_MAX
}
