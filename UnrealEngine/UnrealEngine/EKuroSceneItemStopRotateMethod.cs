using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroComponent.EKuroSceneItemStopRotateMethod")]
public enum EKuroSceneItemStopRotateMethod : byte
{
	KeepCurrent,
	JumpToStart,
	JumpToEnd,
	EKuroSceneItemStopRotateMethod_MAX
}
