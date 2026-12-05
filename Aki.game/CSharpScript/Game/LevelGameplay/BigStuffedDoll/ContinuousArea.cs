namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class ContinuousArea : Area
{
	public int ContinuousIndex;

	public ContinuousArea(int ContinuousIndex, int StartCellIndex, int EndCellIndex, EArrowDirection ArrowDirection)
		: base(StartCellIndex, EndCellIndex, ArrowDirection)
	{
		this.ContinuousIndex = ContinuousIndex;
	}
}
