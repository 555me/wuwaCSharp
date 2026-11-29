using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/LGUI.EToggleChangeStateResult")]
public enum EToggleChangeStateResult : byte
{
	ECS_Success,
	ECS_FailBySameResult,
	ECS_FailByCanExecuteChange,
	ECS_MAX
}
