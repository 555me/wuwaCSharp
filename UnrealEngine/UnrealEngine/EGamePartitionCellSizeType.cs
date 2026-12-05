using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroGamePartition.EGamePartitionCellSizeType")]
public enum EGamePartitionCellSizeType : byte
{
	Default,
	Medium,
	MaxType,
	EGamePartitionCellSizeType_MAX
}
