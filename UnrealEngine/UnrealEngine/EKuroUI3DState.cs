using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRenderingRuntimeBPPlugin.EKuroUI3DState")]
public enum EKuroUI3DState : byte
{
	NotLoaded,
	Loading,
	Loaded,
	EKuroUI3DState_MAX
}
