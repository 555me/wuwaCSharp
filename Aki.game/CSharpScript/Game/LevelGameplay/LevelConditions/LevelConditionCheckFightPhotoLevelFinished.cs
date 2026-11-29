using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFightPhotoLevelFinished : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("LevelId");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			result = 0;
		}
		FightPhotoActivityData activityData = FightPhotoController.Instance.GetActivityData();
		if (activityData == null)
		{
			return false;
		}
		foreach (FightPhotoLevelGroupData levelGroupData in activityData.GetLevelGroupDataList())
		{
			foreach (FightPhotoLevelData levelData in levelGroupData.LevelDataList)
			{
				if (levelData.LevelId == result)
				{
					return levelData.IsFinished;
				}
			}
		}
		return false;
	}
}
