namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public class Area
{
	public int StartCellIndex;

	public int EndCellIndex;

	public EArrowDirection ArrowDirection;

	public Area(int StartCellIndex, int EndCellIndex, EArrowDirection ArrowDirection)
	{
		this.StartCellIndex = StartCellIndex;
		this.EndCellIndex = EndCellIndex;
		this.ArrowDirection = ArrowDirection;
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
