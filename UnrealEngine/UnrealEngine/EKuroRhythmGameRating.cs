using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRhythmGame.EKuroRhythmGameRating")]
public enum EKuroRhythmGameRating : byte
{
	Perfect,
	Great,
	Good,
	Bad,
	Miss,
	EKuroRhythmGameRating_MAX
}
