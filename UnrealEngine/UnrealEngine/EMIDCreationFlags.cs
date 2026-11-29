using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EMIDCreationFlags")]
public enum EMIDCreationFlags : byte
{
	None,
	Transient,
	EMIDCreationFlags_MAX
}
