namespace CSharpScript.Game.LevelGamePlay.BigStuffedDoll;

public static class BigStuffedDefine
{
	public const int BIGSTUFFEDDOLL_RINGCELLCOUNT = 36;

	public const float SINGLECELL_ANGLE = 10f;

	public static int calculateCellSize(int startIndex, int endIndex)
	{
		if (endIndex >= startIndex)
		{
			return endIndex - startIndex + 1;
		}
		return 36 - startIndex + 1 + endIndex;
	}
}
