using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct SpawnSlot(GridPosition pos, EPieceType type, int[]? extra)
{
	public GridPosition Pos = pos;

	public EPieceType Type = type;

	public int[]? Extra = extra;

	public Piece? Piece = null;
}
