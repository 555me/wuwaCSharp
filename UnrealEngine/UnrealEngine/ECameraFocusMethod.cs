using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CinematicCamera.ECameraFocusMethod")]
public enum ECameraFocusMethod : byte
{
	DoNotOverride,
	Manual,
	Tracking,
	Disable,
	MAX
}
