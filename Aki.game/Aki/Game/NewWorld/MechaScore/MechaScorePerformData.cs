using System;

namespace Aki.Game.NewWorld.MechaScore;

public sealed class MechaScorePerformData
{
	public int AccumulatedScore;

	public required int FinalScore;

	public required int GroupId;

	public required bool IsContinuous;

	public required float Multiplier;

	public required int ScoreId;

	public int ScoreItemStyleType;

	public int[] StyleUpgradeThreshold = Array.Empty<int>();

	public string? Tid;

	public required int UiStyleType;
}
