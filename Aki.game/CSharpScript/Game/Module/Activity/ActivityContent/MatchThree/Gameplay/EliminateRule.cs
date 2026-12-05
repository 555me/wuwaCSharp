namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;

public sealed class EliminateRule(EMatchShape shape, int matchDir, int spawnType, int[]? spawnExtraComponents, int pieceEnergy, int pieceScore)
{
	public readonly EMatchShape Shape = shape;

	public readonly int MatchDir = matchDir;

	public readonly int SpawnType = spawnType;

	public readonly int[]? SpawnExtraComponents = spawnExtraComponents;

	public readonly int PieceEnergy = pieceEnergy;

	public readonly int PieceScore = pieceScore;
}
