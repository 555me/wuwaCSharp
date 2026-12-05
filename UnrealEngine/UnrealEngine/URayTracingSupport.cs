using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.URayTracingSupport")]
public enum URayTracingSupport : byte
{
	Supported,
	NotSupportedDxr1_1,
	NotSupportedVideoMemory,
	NotSupportedDevice,
	URayTracingSupport_MAX
}
