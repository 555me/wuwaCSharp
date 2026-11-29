using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsTurnPlan : IDartsFrozenPlan
{
	public string TurnId { get; }

	public EDartsSide ActingSide { get; }

	public int Round { get; }

	public IReadOnlyList<DartsActionPlan> Actions { get; }

	public DartsProjectedMatchState ProjectedEndState { get; }

	public IReadOnlyList<DartsPlanTraceEntry> Trace { get; }

	public int PlanningAttempt { get; }

	public IReadOnlyList<DartsTargetZone> OpeningCheckoutRoute { get; }

	public IReadOnlyList<DartsAbilityTraceEntry> TurnStartAbilityTrace { get; }

	public bool IsFrozen => true;

	public DartsTurnPlan(string turnId, EDartsSide actingSide, int round, IReadOnlyList<DartsActionPlan> actions, in DartsProjectedMatchState projectedEndState, IReadOnlyList<DartsPlanTraceEntry>? trace = null, int planningAttempt = 1, IReadOnlyList<DartsTargetZone>? openingCheckoutRoute = null, IReadOnlyList<DartsAbilityTraceEntry>? turnStartAbilityTrace = null)
	{
		if (string.IsNullOrWhiteSpace(turnId))
		{
			throw new ArgumentException("Turn id is required", "turnId");
		}
		if (actions.Count == 0)
		{
			throw new ArgumentException("A turn plan must contain at least one action", "actions");
		}
		TurnId = turnId;
		ActingSide = actingSide;
		Round = round;
		DartsActionPlan[] array = new DartsActionPlan[actions.Count];
		for (int i = 0; i < actions.Count; i++)
		{
			array[i] = actions[i];
		}
		Actions = array;
		ProjectedEndState = projectedEndState;
		Trace = CopyTrace(trace);
		PlanningAttempt = planningAttempt;
		OpeningCheckoutRoute = Copy(openingCheckoutRoute);
		TurnStartAbilityTrace = Copy(turnStartAbilityTrace);
	}

	private static IReadOnlyList<DartsPlanTraceEntry> CopyTrace(IReadOnlyList<DartsPlanTraceEntry>? trace)
	{
		if (trace == null || trace.Count == 0)
		{
			return Array.Empty<DartsPlanTraceEntry>();
		}
		DartsPlanTraceEntry[] array = new DartsPlanTraceEntry[trace.Count];
		for (int i = 0; i < trace.Count; i++)
		{
			array[i] = trace[i];
		}
		return array;
	}

	private static IReadOnlyList<TValue> Copy<TValue>(IReadOnlyList<TValue>? source)
	{
		if (source == null || source.Count == 0)
		{
			return Array.Empty<TValue>();
		}
		TValue[] array = new TValue[source.Count];
		for (int i = 0; i < source.Count; i++)
		{
			array[i] = source[i];
		}
		return array;
	}
}
