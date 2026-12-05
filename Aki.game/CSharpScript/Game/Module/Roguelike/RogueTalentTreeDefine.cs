namespace CSharpScript.Game.Module.Roguelike;

public class RogueTalentTreeDefine
{
	public const int ROGUE_MAX_TALENT_NODES_IN_ROW = 6;

	public const int ROGUE_TALENT_TREE_TOP_LINE_OFFSET = 0;

	public const int ROGUE_TALENT_TREE_MID_LINE_OFFSET = 6;

	public const int ROGUE_TALENT_TREE_BOTTOM_LINE_OFFSET = 12;

	public const int ROGUE_TALENT_TREE_LEFT_LINE_OFFSET = 18;

	public static int rogueLineIndex2NodeIndex(int lineIndex)
	{
		if (lineIndex >= 18)
		{
			return lineIndex - 18;
		}
		if (lineIndex >= 12)
		{
			return lineIndex - 12;
		}
		if (lineIndex >= 6)
		{
			return lineIndex - 6;
		}
		return lineIndex;
	}
}
