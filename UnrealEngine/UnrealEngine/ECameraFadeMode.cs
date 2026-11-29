using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/Engine.ECameraFadeMode")]
public enum ECameraFadeMode
{
	CFM_Linear,
	CFM_Transient,
	CFM_InOutCubic,
	CFM_OutSine,
	CFM_OutQuart,
	CFM_MAX
}
