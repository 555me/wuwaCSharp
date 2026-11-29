using System;
using System.Collections.Generic;

public class AchievementCategoryData
{
	private int Id;

	public long UUID { get; set; }

	public void OnSetUUID(long uuid)
	{
		Id = (int)UUID;
	}

	public AchievementCategoryData(int id)
	{
		Id = id;
	}

	public int GetId()
	{
		return Id;
	}

	public EAchievementFunctionType GetFunctionType()
	{
		return (EAchievementFunctionType)AchievementConfig.Instance.GetCategoryFunctionType(Id);
	}

	public string GetOrignalTitle()
	{
		return AchievementConfig.Instance.GetCategoryOriginalTitle(Id);
	}

	public string GetTitle()
	{
		return AchievementConfig.Instance.GetCategoryTitle(Id);
	}

	public string GetTexture()
	{
		return AchievementConfig.Instance.GetCategoryTexture(Id);
	}

	public string GetSprite()
	{
		return AchievementConfig.Instance.GetCategorySprite(Id);
	}

	public string GetAchievementCategoryProgress()
	{
		List<AchievementGroupData> achievementCategoryGroups = AchievementModel.Instance.GetAchievementCategoryGroups(Id);
		int num = 0;
		int num2 = 0;
		foreach (AchievementGroupData item in achievementCategoryGroups)
		{
			foreach (AchievementData groupAchievement in AchievementModel.Instance.GetGroupAchievements(item.GetId(), filterShowState: false))
			{
				EAchievementStateEnum finishState = groupAchievement.GetFinishState();
				if ((!groupAchievement.GetHiddenState() || finishState != EAchievementStateEnum.UnFinished) && groupAchievement.GetMaxProgress().HasValue)
				{
					num++;
					if (finishState != EAchievementStateEnum.UnFinished)
					{
						num2++;
					}
				}
			}
		}
		int value = (int)Math.Round((double)num2 * 100.0 / (double)num);
		return $"{value}%";
	}
}
