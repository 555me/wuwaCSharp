namespace CSharpScript.Game.LevelGamePlay.DartsGamePlay.Planning;

public readonly struct DartsProjectedMatchState(int playerRemain, int opponentRemain, EDartsSide? winner)
{
	public int PlayerRemain { get; } = playerRemain;

	public int OpponentRemain { get; } = opponentRemain;

	public EDartsSide? Winner { get; } = winner;
}
