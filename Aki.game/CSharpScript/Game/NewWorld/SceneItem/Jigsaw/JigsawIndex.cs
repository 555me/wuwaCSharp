namespace CSharpScript.Game.NewWorld.SceneItem.Jigsaw;

public class JigsawIndex(int row, int col)
{
	public int Row = row;

	public int Col = col;

	private string? Key;

	private int KeyRow;

	private int KeyCol;

	public void DeepCopy(JigsawIndex other)
	{
		Row = other.Row;
		Col = other.Col;
	}

	public void SetValue(int row, int col)
	{
		Row = row;
		Col = col;
	}

	public bool Equels(JigsawIndex other)
	{
		if (Row == other.Row)
		{
			return Col == other.Col;
		}
		return false;
	}

	public string GetKey()
	{
		if (Key == null || KeyRow != Row || KeyCol != Col)
		{
			Key = Row + "," + Col;
			KeyRow = Row;
			KeyCol = Col;
		}
		return Key;
	}

	public static JigsawIndex GenObjFromKey(string key)
	{
		string[] array = key.Split(',');
		return new JigsawIndex(int.Parse(array[0]), int.Parse(array[1]));
	}

	public static string GenKey(int row, int col)
	{
		return row + "," + col;
	}
}
