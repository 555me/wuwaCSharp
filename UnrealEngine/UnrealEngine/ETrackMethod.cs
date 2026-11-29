using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/KuroFauxPhysics.ETrackMethod")]
public enum ETrackMethod : byte
{
	Prediction,
	SolvingEquations,
	Custom,
	ETrackMethod_MAX
}
