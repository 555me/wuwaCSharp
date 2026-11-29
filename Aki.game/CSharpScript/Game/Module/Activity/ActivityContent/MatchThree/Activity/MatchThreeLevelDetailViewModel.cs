namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class MatchThreeLevelDetailViewModel
{
	public MatchThreeChapterSelectData ChapterData;

	public int DifficultyIndex;

	public int SelectedRoleId;

	public int CurrentLevelId
	{
		get
		{
			if (ChapterData.LevelIds.Count == 0)
			{
				return 0;
			}
			if (DifficultyIndex < 0 || DifficultyIndex >= ChapterData.LevelIds.Count)
			{
				return ChapterData.PrimaryLevelId;
			}
			return ChapterData.LevelIds[DifficultyIndex];
		}
	}
}
