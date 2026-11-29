using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EClientEntityStreamingState")]
public enum EClientEntityStreamingState : byte
{
	Activate,
	Deactivate,
	EClientEntityStreamingState_MAX
}
