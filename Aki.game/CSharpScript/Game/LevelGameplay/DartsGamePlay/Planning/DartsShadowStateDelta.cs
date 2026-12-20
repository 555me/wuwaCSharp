namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public readonly struct DartsShadowStateDelta(int remainBefore, int remainAfter, int appliedScore, EDartsProjectileDisposition disposition, EDartsSide? winnerBefore, EDartsSide? winnerAfter)
{
	public int RemainBefore { get; } = remainBefore;

	public int RemainAfter { get; } = remainAfter;

	public int AppliedScore { get; } = appliedScore;

	public EDartsProjectileDisposition Disposition { get; } = disposition;

	public EDartsSide? WinnerBefore { get; } = winnerBefore;

	public EDartsSide? WinnerAfter { get; } = winnerAfter;
}
