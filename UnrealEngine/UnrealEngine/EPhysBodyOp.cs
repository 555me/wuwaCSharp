using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EPhysBodyOp")]
public enum EPhysBodyOp
{
	PBO_None,
	PBO_Term,
	PBO_MAX
}
