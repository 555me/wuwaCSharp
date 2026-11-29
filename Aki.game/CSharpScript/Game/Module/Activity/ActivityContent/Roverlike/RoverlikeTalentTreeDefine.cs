namespace CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;

public static class RoverlikeTalentTreeDefine
{
	public const int ROVERLIKE_MAX_TALENT_NODES_IN_ROW = 6;

	public const int ROVERLIKE_TALENT_TREE_TOP_LINE_OFFSET = 0;

	public const int ROVERLIKE_TALENT_TREE_MID_LINE_OFFSET = 6;

	public const int ROVERLIKE_TALENT_TREE_BOTTOM_LINE_OFFSET = 12;

	public const int ROVERLIKE_TALENT_TREE_LEFT_LINE_OFFSET = 18;

	public const string ROVERLIKE_TALENT_NODE_PREFAB_NOR = "UiItem_RoverRougeTalentTreeNorNode";

	public const string ROVERLIKE_TALENT_NODE_PREFAB_SP = "UiItem_RoverRougeTalentTreeSPNode";

	public const string ROVERLIKE_TALENT_TREE_TYPE_TEXT_LEFT = "RoverRogue_TalentTree_TypeLeft";

	public const string ROVERLIKE_TALENT_TREE_TYPE_TEXT_MIDDLE = "RoverRogue_TalentTree_TypeMiddle";

	public const string ROVERLIKE_TALENT_TREE_TYPE_TEXT_RIGHT = "RoverRogue_TalentTree_TypeRight";

	public const string ROVERLIKE_TALENT_TREE_ACTIVATE_TEXT = "RoverRogue_TalentTree_Activate";

	public const string ROVERLIKE_TALENT_TREE_NEXT_TITLE_UNLOCK = "RoverRogue_TalentTreeUnlockShow";

	public const string ROVERLIKE_TALENT_TREE_NEXT_TITLE_UPGRADE = "PrefabTextItem_124464148_Text";

	public static int RoverlikeLineIndex2NodeIndex(int lineIndex)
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
