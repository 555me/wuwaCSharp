using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EWorldPartitionTriggerVolumeState")]
public enum EWorldPartitionTriggerVolumeState : byte
{
	Default,
	StreamingSourceIn,
	StreamingSourceOut,
	EWorldPartitionTriggerVolumeState_MAX
}
