using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

public readonly struct DartsSequencePlayRequest
{
	public required ULevelSequence? Sequence { get; init; }

	public UStaticMesh? DartMesh { get; init; }

	public AActor? PlayerActor { get; init; }

	public required EDartsSequenceDartBindingMode DartBindingMode { get; init; }

	public required bool ApplyPlayerGender { get; init; }

	public required bool ApplyOpponentHologram { get; init; }

	public required bool UseOpponentHologram { get; init; }

	public required bool RestoreGameplayUiAfterPlay { get; init; }
}
