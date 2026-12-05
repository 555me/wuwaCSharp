using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroComponent.ESimpleRunState")]
public enum ESimpleRunState : byte
{
	Stop,
	Run,
	Wait,
	ESimpleRunState_MAX
}
