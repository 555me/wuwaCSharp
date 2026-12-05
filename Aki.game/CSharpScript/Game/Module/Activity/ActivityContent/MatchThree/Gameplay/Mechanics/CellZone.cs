namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.Mechanics;

public readonly struct CellZone(int rowStart, int rowEnd, int colStart, int colEnd)
{
	public readonly int RowStart = rowStart;

	public readonly int RowEnd = rowEnd;

	public readonly int ColStart = colStart;

	public readonly int ColEnd = colEnd;

	public bool Contains(int row, int col)
	{
		if (row >= RowStart && row <= RowEnd && col >= ColStart)
		{
			return col <= ColEnd;
		}
		return false;
	}
}
