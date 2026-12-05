using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/PhysicsCore.EAngularConstraintMotion")]
public enum EAngularConstraintMotion
{
	ACM_Free,
	ACM_Limited,
	ACM_Locked,
	ACM_MAX
}
