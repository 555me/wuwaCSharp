using System;
using System.Collections.Generic;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public sealed class DartsProjectilePlan : IDartsFrozenPlan
{
	public int ProjectileIndex { get; }

	public EDartsAiStage Stage { get; }

	public DartsTargetZone Target { get; }

	public EDartsHitMode HitMode { get; }

	public DartsBoardLocal BoardLocal { get; }

	public EDartsRegion Region { get; }

	public EDartsRadialBand RadialBand { get; }

	public int SectorBaseScore { get; }

	public int RawScore { get; }

	public int AppliedScore { get; }

	public EDartsProjectileDisposition Disposition { get; }

	public int RemainBefore { get; }

	public int RemainAfter { get; }

	public IReadOnlyList<string> Effects { get; }

	public bool LocksRegionNextPlayerTurn { get; }

	public DartsSkillBubblePlan? Bubble { get; }

	public bool IsFrozen => true;

	public bool IsScoreBearing => Disposition != EDartsProjectileDisposition.IgnoredAfterCheckout;

	public DartsProjectilePlan(int projectileIndex, EDartsAiStage stage, DartsTargetZone target, EDartsHitMode hitMode, DartsBoardLocal boardLocal, EDartsRegion region, EDartsRadialBand radialBand, int sectorBaseScore, int rawScore, int appliedScore, EDartsProjectileDisposition disposition, int remainBefore, int remainAfter, IReadOnlyList<string>? effects = null, bool locksRegionNextPlayerTurn = false, DartsSkillBubblePlan? bubble = null)
	{
		ProjectileIndex = projectileIndex;
		Stage = stage;
		Target = target;
		HitMode = hitMode;
		BoardLocal = new DartsBoardLocal
		{
			Xmm = boardLocal.Xmm,
			Ymm = boardLocal.Ymm
		};
		Region = region;
		RadialBand = radialBand;
		SectorBaseScore = sectorBaseScore;
		RawScore = rawScore;
		AppliedScore = appliedScore;
		Disposition = disposition;
		RemainBefore = remainBefore;
		RemainAfter = remainAfter;
		Effects = CopyEffects(effects);
		LocksRegionNextPlayerTurn = locksRegionNextPlayerTurn;
		Bubble = bubble;
	}

	private static IReadOnlyList<string> CopyEffects(IReadOnlyList<string>? effects)
	{
		if (effects == null || effects.Count == 0)
		{
			return Array.Empty<string>();
		}
		string[] array = new string[effects.Count];
		for (int i = 0; i < effects.Count; i++)
		{
			array[i] = effects[i];
		}
		return array;
	}
}
