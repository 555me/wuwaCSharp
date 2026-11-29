using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroInput.EGlobalKuroForceFeedbackType")]
public enum EGlobalKuroForceFeedbackType : byte
{
	Always,
	Sometimes,
	Never,
	EGlobalKuroForceFeedbackType_MAX
}
