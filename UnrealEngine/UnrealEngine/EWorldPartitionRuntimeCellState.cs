using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EWorldPartitionRuntimeCellState")]
public enum EWorldPartitionRuntimeCellState : byte
{
	Unloaded,
	Loaded,
	Activated,
	EWorldPartitionRuntimeCellState_MAX
}
