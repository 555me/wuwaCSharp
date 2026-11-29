using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SMSystem.ETransitionRule")]
public enum ETransitionRule
{
	TransitionRule_Priority,
	TransitionRule_Weight,
	TransitionRule_MAX
}
