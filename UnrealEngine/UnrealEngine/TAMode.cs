using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/TASdkPlugin.TAMode")]
public enum TAMode : byte
{
	NORMAL,
	DEBUG,
	DEBUG_ONLY,
	TAMode_MAX
}
