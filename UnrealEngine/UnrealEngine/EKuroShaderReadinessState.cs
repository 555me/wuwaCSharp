using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroShaderReadiness.EKuroShaderReadinessState")]
public enum EKuroShaderReadinessState : byte
{
	Unregistered,
	WaitingForFiles,
	WaitingForMount,
	Mounting,
	WaitingForCompile,
	StartingCompile,
	CompileStarted,
	Deferred,
	Failed,
	EKuroShaderReadinessState_MAX
}
