using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroVoxelRuntime.EKuroVoxelCaveType")]
public enum EKuroVoxelCaveType : byte
{
	Cave = 0,
	Room = 1,
	Transition = 2,
	RoomTransition = 3,
	BigWorld = 254,
	Default = byte.MaxValue
}
