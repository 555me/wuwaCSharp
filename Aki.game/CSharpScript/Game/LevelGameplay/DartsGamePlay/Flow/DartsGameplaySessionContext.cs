using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public class DartsGameplaySessionContext
{
	public required DartsModel Model { get; init; }

	public required DartsRuntimeConfig Config { get; init; }

	public required int ChallengeId { get; init; }

	public required DartsBoardCameraController BoardCamera { get; init; }

	public DartsRolePreviewCameraController? PrepareRoleCamera { get; set; }

	public required DartsPreparedResources PreparedResources { get; init; }

	public required int Generation { get; init; }

	public required DartsCancellationToken Token { get; init; }

	public required Action<DartsFinishPayload, DartsCancellationToken> FinishMatch { get; init; }

	public required Action<bool> OnFinished { get; init; }

	public required Action<string> OnFatalError { get; init; }
}
