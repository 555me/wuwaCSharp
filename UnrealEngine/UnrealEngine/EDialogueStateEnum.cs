using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SequenceDialogue.EDialogueStateEnum")]
public enum EDialogueStateEnum : byte
{
	SkipTarget,
	EDialogueStateEnum_MAX
}
