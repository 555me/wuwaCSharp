using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/MovieScene.EMovieSceneSequenceFlags")]
public enum EMovieSceneSequenceFlags : byte
{
	None = 0,
	Volatile = 1,
	BlockingEvaluation = 2,
	InheritedFlags = Volatile,
	EMovieSceneSequenceFlags_MAX = 3
}
