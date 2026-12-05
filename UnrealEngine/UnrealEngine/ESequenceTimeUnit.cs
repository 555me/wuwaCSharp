using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SequencerScripting.ESequenceTimeUnit")]
public enum ESequenceTimeUnit : byte
{
	DisplayRate,
	TickResolution,
	ESequenceTimeUnit_MAX
}
