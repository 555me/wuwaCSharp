using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.EAnimLinkMethod")]
public enum EAnimLinkMethod
{
	Absolute,
	Relative,
	Proportional,
	EAnimLinkMethod_MAX
}
