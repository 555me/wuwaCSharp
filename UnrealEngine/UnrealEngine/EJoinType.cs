using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMath.EJoinType")]
public enum EJoinType : byte
{
	Square,
	Round,
	Miter,
	EJoinType_MAX
}
