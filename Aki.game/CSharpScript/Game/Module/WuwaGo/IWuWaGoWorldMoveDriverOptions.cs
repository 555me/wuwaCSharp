using System;
using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo;

public interface IWuWaGoWorldMoveDriverOptions
{
	IReadOnlyList<IWuWaGoWorldMoveTarget> Targets { get; }

	Vector FromWorldPosition { get; }

	Vector ToWorldPosition { get; }

	int? DurationMs { get; }

	float? Speed { get; }

	int? TimeoutMs { get; }

	int? TickIntervalMs { get; }

	int? SettleDurationMs { get; }

	float? EarlyStopStepRatio { get; }

	float? ArriveTolerance { get; }

	Func<bool>? ShouldAbort { get; }

	EWuWaGoTimeStopPolicy? TimeStopPolicy { get; }

	IWuWaGoWorldMoveHooks? Hooks { get; }
}
