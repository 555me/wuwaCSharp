public class ContinuousRingArea : RingArea
{
	public int ContinuousIndex;

	public ContinuousRingArea(int continuousIndex, int startCellIndex, int endCellIndex, EArrowDirection arrowDirection)
		: base(startCellIndex, endCellIndex, arrowDirection)
	{
		ContinuousIndex = continuousIndex;
	}
}
