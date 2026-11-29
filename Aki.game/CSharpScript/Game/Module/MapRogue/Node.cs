namespace CSharpScript.Game.Module.MapRogue;

public class Node
{
	public int Id;

	public IPos Position = new Pos
	{
		X = 0,
		Y = 0
	};

	public int F;

	public int G;

	public int H;

	public int Cost;

	public Node? ParentNode;

	public bool IsOnClosedList;

	public bool IsOnOpenList;

	public bool IsWalkable = true;

	public Node(INodeConstructor aParams)
	{
		Id = aParams.GridId;
		Position = aParams.Position;
		Cost = aParams.Cost;
		H = 0;
		G = 0;
		F = 0;
		ParentNode = null;
		IsOnClosedList = false;
		IsOnOpenList = false;
		IsWalkable = aParams.Walkable;
	}

	private void CalculateF()
	{
		F = G + H;
	}

	public void SetG(int gValue)
	{
		G = gValue;
		CalculateF();
	}

	public void SetH(int hValue)
	{
		H = hValue;
		CalculateF();
	}

	public void SetValueToZero()
	{
		F = (G = (H = 0));
	}
}
