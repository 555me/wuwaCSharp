namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Ability;

public readonly struct DartsAbilityEvaluationContext(int round, int remain, int opponentRemain, int projectileIndex, bool hasCheckoutRoute, int playerPreviousTurnRecordCount, int playerRemain, int playerLastRoundScore, bool canHitRemainScore)
{
	public int Round { get; } = round;

	public int Remain { get; } = remain;

	public int OpponentRemain { get; } = opponentRemain;

	public int ProjectileIndex { get; } = projectileIndex;

	public bool HasCheckoutRoute { get; } = hasCheckoutRoute;

	public int PlayerPreviousTurnRecordCount { get; } = playerPreviousTurnRecordCount;

	public int PlayerRemain { get; } = playerRemain;

	public int PlayerLastRoundScore { get; } = playerLastRoundScore;

	public bool CanHitRemainScore { get; } = canHitRemainScore;
}
