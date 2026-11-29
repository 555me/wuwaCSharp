using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroAudio.EAudioFadeCurve")]
public enum EAudioFadeCurve : byte
{
	Log3,
	Sine,
	Log1,
	InvSCurve,
	Linear,
	SCurve,
	Exp1,
	SineRecip,
	Exp3,
	EAudioFadeCurve_MAX
}
