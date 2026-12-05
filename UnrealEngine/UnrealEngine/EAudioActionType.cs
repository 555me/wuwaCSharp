using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAudio.EAudioActionType")]
public enum EAudioActionType : byte
{
	Stop,
	Pause,
	Resume,
	Break,
	ReleaseEnvelope,
	EAudioActionType_MAX
}
