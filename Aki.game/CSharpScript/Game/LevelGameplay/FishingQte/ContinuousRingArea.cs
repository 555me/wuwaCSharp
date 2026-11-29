namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class ContinuousRingArea : RingArea
{
	public int ContinuousIndex { get; set; }

	public ContinuousRingArea(int continuousIndex, int startCellIndex, int endCellIndex, EArrowDirection arrowDirection)
		: base(startCellIndex, endCellIndex, arrowDirection)
	{
		ContinuousIndex = continuousIndex;
	}
}
