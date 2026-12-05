using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroMechanismSequenceRuntime.EMechanismEventExecuteType")]
public enum EMechanismEventExecuteType : byte
{
	Trigger,
	Start,
	Tick,
	End,
	EMechanismEventExecuteType_MAX
}
