using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class MatchThreeChapterSelectData
{
	public int Chapter;

	public bool IsEndless;

	public List<int> LevelIds = new List<int>();

	public int NormalLevelId
	{
		get
		{
			if (LevelIds.Count <= 0)
			{
				return 0;
			}
			return LevelIds[0];
		}
	}

	public int HardLevelId
	{
		get
		{
			if (LevelIds.Count <= 1)
			{
				return 0;
			}
			return LevelIds[1];
		}
	}

	public int PrimaryLevelId
	{
		get
		{
			if (LevelIds.Count <= 0)
			{
				return 0;
			}
			return LevelIds[0];
		}
	}
}
