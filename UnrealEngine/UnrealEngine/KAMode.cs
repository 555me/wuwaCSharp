using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KRDataAnalyticsPlugin.KAMode")]
public enum KAMode : byte
{
	NORMAL,
	DEBUG,
	DEBUG_ONLY,
	KAMode_MAX
}
