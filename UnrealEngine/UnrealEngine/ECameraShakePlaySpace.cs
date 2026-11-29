using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ECameraShakePlaySpace")]
public enum ECameraShakePlaySpace : byte
{
	CameraLocal,
	World,
	UserDefined,
	ECameraShakePlaySpace_MAX
}
