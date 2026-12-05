using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ECharViewDirectionStateType")]
public enum ECharViewDirectionStateType : byte
{
	LockDirection,
	AimDirection,
	FaceDirection,
	LookAtDirection,
	CameraDirection,
	ECharViewDirectionStateType_MAX
}
