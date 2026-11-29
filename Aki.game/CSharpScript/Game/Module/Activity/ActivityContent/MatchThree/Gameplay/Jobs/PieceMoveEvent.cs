using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Core;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Jobs;

public struct PieceMoveEvent(int fromCol, int toCol, int fromRow, int toRow, Piece piece)
{
	public int FromCol = fromCol;

	public int ToCol = toCol;

	public int FromRow = fromRow;

	public int ToRow = toRow;

	public Piece Piece = piece;
}
