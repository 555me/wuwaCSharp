using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/CoreUObject.ERangeBoundTypes")]
public enum ERangeBoundTypes
{
	Exclusive,
	Inclusive,
	Open,
	ERangeBoundTypes_MAX
}
