using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroFastCollision.ECollisionShapeKind")]
public enum ECollisionShapeKind : byte
{
	Sphere,
	Box,
	Capsule,
	Cone,
	ECollisionShapeKind_MAX
}
