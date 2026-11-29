namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.View;

public class DartsStatsSnapshot
{
	public required EDartsMode Mode { get; init; }

	public required int RoundsPlayed { get; init; }

	public required int ThrowCount { get; init; }

	public required int AppliedScoreTotal { get; init; }

	public required float RoundAverage { get; init; }

	public required float ThrowAverage { get; init; }

	public required int LowTonCount { get; init; }

	public required int HatTrickCount { get; init; }
}
