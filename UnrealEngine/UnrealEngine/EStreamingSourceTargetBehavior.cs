using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EStreamingSourceTargetBehavior")]
public enum EStreamingSourceTargetBehavior : byte
{
	Include,
	Exclude,
	EStreamingSourceTargetBehavior_MAX
}
