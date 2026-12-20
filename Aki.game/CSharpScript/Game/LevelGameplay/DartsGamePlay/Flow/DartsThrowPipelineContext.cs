using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Presentation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Flow;

public class DartsThrowPipelineContext
{
	public required DartsModel Model { get; init; }

	public required DartsPresentationCoordinator Presentation { get; init; }

	public required DartsBoardEffectController BoardEffects { get; init; }

	public required Func<DartsAsyncGuard, bool> IsGuardCurrent { get; init; }

	public required Action<string> OnFatalError { get; init; }

	public Action<DartsThrowRecord>? OnCommitted { get; init; }
}
