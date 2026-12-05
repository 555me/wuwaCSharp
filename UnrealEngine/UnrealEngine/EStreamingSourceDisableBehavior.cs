using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EStreamingSourceDisableBehavior")]
public enum EStreamingSourceDisableBehavior : byte
{
	None,
	Render,
	EStreamingSourceDisableBehavior_MAX
}
