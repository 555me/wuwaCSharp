using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/MovieScene.EMovieScenePositionType")]
public enum EMovieScenePositionType : byte
{
	Frame,
	Time,
	MarkedFrame,
	EMovieScenePositionType_MAX
}
