using UnrealEngine.Service;
using UnrealEngine.Service.Flags;

namespace UnrealEngine;

[UEnum(EEnumFlags.None)]
[UnrealObjectPath("/Script/MovieScene.EMovieSceneCompletionMode")]
public enum EMovieSceneCompletionMode : byte
{
	KeepState,
	RestoreState,
	ProjectDefault,
	EMovieSceneCompletionMode_MAX
}
