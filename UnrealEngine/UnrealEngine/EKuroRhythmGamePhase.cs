using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRhythmGame.EKuroRhythmGamePhase")]
public enum EKuroRhythmGamePhase : byte
{
	Uninitialized,
	Initializing,
	LoadingChart,
	Ready,
	Playing,
	Paused,
	Finished,
	Failed,
	Error,
	EKuroRhythmGamePhase_MAX
}
