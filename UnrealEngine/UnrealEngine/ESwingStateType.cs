using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAnim.ESwingStateType")]
public enum ESwingStateType : byte
{
	None,
	EnterSwing,
	LoopSwing,
	LeftLoopSwing,
	ExitSwing,
	ESwingStateType_MAX
}
