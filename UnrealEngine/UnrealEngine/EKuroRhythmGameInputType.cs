using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRhythmGame.EKuroRhythmGameInputType")]
public enum EKuroRhythmGameInputType : byte
{
	TapLeft,
	TapRight,
	FlickLeft,
	FlickRight,
	Line,
	EKuroRhythmGameInputType_MAX
}
