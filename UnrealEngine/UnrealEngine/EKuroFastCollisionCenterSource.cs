using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroFastCollision.EKuroFastCollisionCenterSource")]
public enum EKuroFastCollisionCenterSource : byte
{
	ManualVars,
	OwnerRoot,
	SceneComponent,
	EKuroFastCollisionCenterSource_MAX
}
