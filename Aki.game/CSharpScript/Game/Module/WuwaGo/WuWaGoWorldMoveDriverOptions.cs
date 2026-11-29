using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo;

public class WuWaGoWorldMoveDriverOptions : IWuWaGoWorldMoveDriverOptions
{
	public required IReadOnlyList<IWuWaGoWorldMoveTarget> Targets { get; init; }

	public required Vector FromWorldPosition { get; init; }

	public required Vector ToWorldPosition { get; init; }

	public int? DurationMs { get; init; }

	public float? Speed { get; init; }

	public int? TimeoutMs { get; init; }

	public int? TickIntervalMs { get; init; }

	public int? SettleDurationMs { get; init; }

	public float? EarlyStopStepRatio { get; init; }

	public float? ArriveTolerance { get; init; }

	public Func<bool>? ShouldAbort { get; init; }

	public EWuWaGoTimeStopPolicy? TimeStopPolicy { get; init; }

	public IWuWaGoWorldMoveHooks? Hooks { get; init; }
}
