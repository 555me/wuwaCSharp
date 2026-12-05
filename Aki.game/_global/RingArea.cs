public class RingArea
{
	public int StartCellIndex;

	public int EndCellIndex;

	public EArrowDirection ArrowDirection;

	public RingArea(int startCellIndex, int endCellIndex, EArrowDirection arrowDirection)
	{
		StartCellIndex = startCellIndex;
		EndCellIndex = endCellIndex;
		ArrowDirection = arrowDirection;
	}

	public void OnArrowDirectionReverse()
	{
		switch (ArrowDirection)
		{
		case EArrowDirection.Clockwise:
			ArrowDirection = EArrowDirection.Anticlockwise;
			break;
		case EArrowDirection.Anticlockwise:
			ArrowDirection = EArrowDirection.Clockwise;
			break;
		}
	}
}
