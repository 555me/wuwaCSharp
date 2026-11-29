using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroRhythmGame.EKuroRhythmGameNoteType")]
public enum EKuroRhythmGameNoteType : byte
{
	None,
	KuroTapA,
	KuroTapB,
	KuroTapLeft,
	KuroTapRight,
	KuroFlickLeft,
	KuroFlickRight,
	Kuro3DFlickLeft,
	Kuro3DFlickRight,
	KuroLine,
	KuroLineHold,
	KuroLineHit,
	KuroEvent,
	EKuroRhythmGameNoteType_MAX
}
