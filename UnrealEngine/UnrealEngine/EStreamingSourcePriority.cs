using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EStreamingSourcePriority")]
public enum EStreamingSourcePriority : byte
{
	Highest = 0,
	High = 64,
	Normal = 128,
	Low = 192,
	Lowest = byte.MaxValue,
	Default = Normal
}
