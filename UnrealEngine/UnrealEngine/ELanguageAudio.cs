using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/SequenceDialogue.ELanguageAudio")]
public enum ELanguageAudio : byte
{
	All,
	zh,
	en,
	ja,
	ko,
	Count,
	ELanguageAudio_MAX
}
