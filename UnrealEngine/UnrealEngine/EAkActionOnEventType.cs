using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/AkAudio.EAkActionOnEventType")]
public enum EAkActionOnEventType : byte
{
	Stop,
	Pause,
	Resume,
	Break,
	ReleaseEnvelope,
	EAkActionOnEventType_MAX
}
