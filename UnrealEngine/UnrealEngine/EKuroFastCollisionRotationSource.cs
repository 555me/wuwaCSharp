using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroFastCollision.EKuroFastCollisionRotationSource")]
public enum EKuroFastCollisionRotationSource : byte
{
	Manual,
	OwnerRoot,
	SceneComponent,
	EKuroFastCollisionRotationSource_MAX
}
