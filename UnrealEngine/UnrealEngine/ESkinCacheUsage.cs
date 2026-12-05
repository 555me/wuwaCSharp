using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ESkinCacheUsage")]
public enum ESkinCacheUsage : byte
{
	Auto = 0,
	Disabled = byte.MaxValue,
	Enabled = 1
}
