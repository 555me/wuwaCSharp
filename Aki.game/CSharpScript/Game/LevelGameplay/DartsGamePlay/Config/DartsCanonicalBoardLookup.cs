using System;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Simulation;

namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;

public sealed class DartsCanonicalBoardLookup
{
	private readonly DartsBoardLocal?[] CanonicalPointsByRawScore;

	public DartsTargetZone[] ScoringZones { get; }

	public DartsCanonicalBoardLookup(DartsBoardGeometryConfig geometry)
	{
		ScoringZones = DartsScoreUtil.BuildCanonicalScoringZones(geometry);
		int num = 0;
		for (int i = 0; i < ScoringZones.Length; i++)
		{
			num = Math.Max(num, ScoringZones[i].RawScore);
		}
		CanonicalPointsByRawScore = new DartsBoardLocal?[num + 1];
		for (int j = 0; j <= num; j++)
		{
			CanonicalPointsByRawScore[j] = DartsScoreUtil.CreateCanonicalPointForScore(j, geometry);
		}
	}

	public bool TryGetCanonicalPoint(int rawScore, out DartsBoardLocal point)
	{
		if (rawScore >= 0 && rawScore < CanonicalPointsByRawScore.Length && CanonicalPointsByRawScore[rawScore].HasValue)
		{
			point = CanonicalPointsByRawScore[rawScore].Value;
			return true;
		}
		point = default;
		return false;
	}

	public bool CanScoreWithSingleDart(int rawScore)
	{
		if (rawScore > 0 && rawScore < CanonicalPointsByRawScore.Length)
		{
			return CanonicalPointsByRawScore[rawScore].HasValue;
		}
		return false;
	}
}
