using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.EAutomationEventType")]
public enum EAutomationEventType : byte
{
	Info,
	Warning,
	Error,
	EAutomationEventType_MAX
}
