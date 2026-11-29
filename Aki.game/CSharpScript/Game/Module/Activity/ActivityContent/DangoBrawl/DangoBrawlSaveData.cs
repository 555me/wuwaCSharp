namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlSaveData
{
	public int LevelId;

	public int RoundNum;

	public int RoleId;

	public DangoBrawlSaveData(int levelId, int roundNum, int roleId)
	{
		LevelId = levelId;
		RoundNum = roundNum;
		RoleId = roleId;
	}
}
