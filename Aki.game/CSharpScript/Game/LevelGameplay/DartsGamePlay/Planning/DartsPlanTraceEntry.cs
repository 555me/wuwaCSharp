using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public readonly struct DartsPlanTraceEntry(int projectileIndex, EDartsAiStage stage, DartsTargetZone baseTarget, DartsTargetZone strategyTarget, DartsTargetZone finalTarget, EDartsHitMode hitMode, int remainBefore, int remainAfter, int otherRemainBefore, bool hasCheckoutRoute, DartsTargetZone[] checkoutRoute, bool strategyErrorApplied, DartsEffectCommand? selectedAbility, IReadOnlyList<DartsEffectCommand>? overriddenAbilities, bool preventBustApplied, EDartsRegion initialHitRegion, int initialHitSectorBaseScore, IReadOnlyList<DartsAbilityTraceEntry>? beforeAbilityTrace, IReadOnlyList<DartsAbilityTraceEntry>? bustProtectionTrace, int preventBustRetryCount, bool preventBustFallbackApplied, bool blockRouteTargetHit, IReadOnlyList<DartsAbilityTraceEntry>? afterAbilityTrace)
{
	public int ProjectileIndex { get; } = projectileIndex;

	public EDartsAiStage Stage { get; } = stage;

	public DartsTargetZone BaseTarget { get; } = baseTarget;

	public DartsTargetZone StrategyTarget { get; } = strategyTarget;

	public DartsTargetZone FinalTarget { get; } = finalTarget;

	public EDartsHitMode HitMode { get; } = hitMode;

	public int RemainBefore { get; } = remainBefore;

	public int RemainAfter { get; } = remainAfter;

	public int OtherRemainBefore { get; } = otherRemainBefore;

	public bool HasCheckoutRoute { get; } = hasCheckoutRoute;

	public IReadOnlyList<DartsTargetZone> CheckoutRoute { get; } = checkoutRoute;

	public bool StrategyErrorApplied { get; } = strategyErrorApplied;

	public DartsEffectCommand? SelectedAbility { get; } = selectedAbility;

	public IReadOnlyList<DartsEffectCommand> OverriddenAbilities { get; } = Copy(overriddenAbilities);

	public bool PreventBustApplied { get; } = preventBustApplied;

	public EDartsRegion InitialHitRegion { get; } = initialHitRegion;

	public int InitialHitSectorBaseScore { get; } = initialHitSectorBaseScore;

	public IReadOnlyList<DartsAbilityTraceEntry> BeforeAbilityTrace { get; } = Copy(beforeAbilityTrace);

	public IReadOnlyList<DartsAbilityTraceEntry> BustProtectionTrace { get; } = Copy(bustProtectionTrace);

	public int PreventBustRetryCount { get; } = preventBustRetryCount;

	public bool PreventBustFallbackApplied { get; } = preventBustFallbackApplied;

	public bool BlockRouteTargetHit { get; } = blockRouteTargetHit;

	public IReadOnlyList<DartsAbilityTraceEntry> AfterAbilityTrace { get; } = Copy(afterAbilityTrace);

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
