namespace CSharpScript.Game.LevelGamePlay.FishingQte;

public class RingArea
{
	public int StartCellIndex { get; set; }

	public int EndCellIndex { get; set; }

	public EArrowDirection ArrowDirection { get; set; }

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
