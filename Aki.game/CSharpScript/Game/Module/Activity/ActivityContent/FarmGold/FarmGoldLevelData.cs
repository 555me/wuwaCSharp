using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;

public class FarmGoldLevelData
{
	private int ActivityId;

	private int InstId;

	private int StartTime;

	protected bool IsOpen;

	private int Point;

	private bool HasGetLevelReward;

	private int? CurrentSelectDifficult;

	private int Index;

	public bool HasSelectDifficult => CurrentSelectDifficult.HasValue;

	public int GetInstId()
	{
		return InstId;
	}

	public int GetStartTime()
	{
		return StartTime;
	}

	public bool GetIsOpen()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldActivity config = GetConfig();
		int preLevel = config.PreLevel;
		bool flag = true;
		if (preLevel > 0)
		{
			FarmGoldLevelData farmGoldLevelData = (ActivityModel.Instance.GetActivityById(ActivityId) as FarmGoldData)?.GetLevelInfoByInstId(preLevel);
			if (farmGoldLevelData != null)
			{
				flag = farmGoldLevelData.GetIfPassLevel();
			}
		}
		return (TimeUtil.Instance.GetServerTime() >= (double)StartTime) & flag;
	}

	public bool GetIfPassLevel()
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		int point = Point;
		FarmGoldActivity config = GetConfig();
		return point >= config.PassScore;
	}

	public int GetPoint()
	{
		return Point;
	}

	public int GetIndex()
	{
		return Index;
	}

	public bool GetHasGetLevelReward()
	{
		return HasGetLevelReward;
	}

	public FarmGoldActivity GetConfig()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		return FarmGoldConfig.Instance.GetFarmGoldConfigByActivityIdAndInstId(ActivityId, InstId);
	}

	public int GetRecommendLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldDifficulty difficultConfig = GetDifficultConfig();
		return difficultConfig.RecommendedLevel;
	}

	public bool GetFinishState()
	{
		return GetIfPassLevel();
	}

	public bool GetRedDotState()
	{
		return GetNewOpenState();
	}

	public int GetSelectDifficultIndex()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentSelectDifficult.HasValue)
		{
			IReadOnlyList<FarmGoldDifficulty> farmGoldDifficultList = FarmGoldConfig.Instance.GetFarmGoldDifficultList(ActivityId, InstId);
			for (int i = 0; i < farmGoldDifficultList.Count; i++)
			{
				FarmGoldDifficulty val = farmGoldDifficultList[i];
				if (val.Id == CurrentSelectDifficult.Value)
				{
					return i;
				}
			}
			return 0;
		}
		if (Index > 0)
		{
			FarmGoldLevelData farmGoldLevelData = (ActivityModel.Instance.GetActivityById(ActivityId) as FarmGoldData)?.GetLevelDataByIndex(Index - 1);
			if (farmGoldLevelData != null)
			{
				return farmGoldLevelData.GetSelectDifficultIndex();
			}
		}
		return 0;
	}

	public void SaveDifficultyState()
	{
		ActivityModel.Instance.SaveActivityData(ActivityId, InstId, 1, 0, CurrentSelectDifficult ?? 1);
	}

	private void LoadDifficultyState()
	{
		int defualDifficultyId = GetDefualDifficultyId();
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(ActivityId, defualDifficultyId, InstId, 1, 0);
		if (activityCacheData != 0)
		{
			CurrentSelectDifficult = activityCacheData;
		}
	}

	private int GetDefualDifficultyId()
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldActivity farmGoldConfigByActivityIdAndInstId = FarmGoldConfig.Instance.GetFarmGoldConfigByActivityIdAndInstId(ActivityId, InstId);
		return farmGoldConfigByActivityIdAndInstId.GetDifficultyOptionsArray()[0];
	}

	public string GetInstanceBg()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		return instanceConfig.BannerPath;
	}

	public int GetSelectDifficult()
	{
		if (CurrentSelectDifficult.HasValue)
		{
			return CurrentSelectDifficult.Value;
		}
		if (Index > 0)
		{
			FarmGoldLevelData farmGoldLevelData = (ActivityModel.Instance.GetActivityById(ActivityId) as FarmGoldData)?.GetLevelDataByIndex(Index - 1);
			if (farmGoldLevelData != null)
			{
				return farmGoldLevelData.GetSelectDifficult();
			}
		}
		return 1;
	}

	public FarmGoldDifficulty GetDifficultConfig()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		return FarmGoldConfig.Instance.GetFarmGoldDifficultById(GetSelectDifficult());
	}

	public void SetDifficult(int difficult)
	{
		CurrentSelectDifficult = difficult;
		SaveDifficultyState();
	}

	public bool GetNewOpenState()
	{
		if (ActivityModel.Instance.GetActivityCacheData(ActivityId, 0, InstId, 0, 0) == 0)
		{
			return GetIsOpen();
		}
		return false;
	}

	public string GetUnlockTimeText()
	{
		if (TimeUtil.Instance.GetServerTime() < (double)StartTime)
		{
			ICountDown remainTimeDataFormat = TimeUtil.Instance.GetRemainTimeDataFormat3((double)StartTime - TimeUtil.Instance.GetServerTime());
			return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FarmGoldUnLockTime", (string)null), new string[1] { remainTimeDataFormat.CountDownText });
		}
		return ConfigMultiTextLang.GetLocalTextNew("FarmGoldUnlockCondition", (string)null);
	}

	public void SaveOpenState()
	{
		if (GetIsOpen())
		{
			ActivityModel.Instance.SaveActivityData(ActivityId, InstId, 0, 0, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
		}
	}

	public string GetNameText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		return ConfigMultiTextLang.GetLocalTextNew(instanceConfig.MapName, (string)null);
	}

	public string GetDescText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		return ConfigMultiTextLang.GetLocalTextNew(instanceConfig.DungeonDesc, (string)null);
	}

	public string GetSubTitleText()
	{
		return ConfigMultiTextLang.GetLocalTextNew("Activity_103300004_DungeonGrade", (string)null);
	}

	public string GetSubTitleValueText(bool isSelected)
	{
		string text = Point.ToString();
		if (isSelected)
		{
			return "<color=#8e6826>" + text + "</color>";
		}
		return "<color=#a18145>" + text + "</color>";
	}

	public List<int> GetRecommendElement()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		List<int> list = new List<int>();
		for (int i = 0; i < instanceConfig.RecommendElementLength; i++)
		{
			list.Add(instanceConfig.RecommendElement(i));
		}
		return list;
	}

	public List<FarmGoldRecommendTag> GetRecommendTagConfigList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldActivity config = GetConfig();
		List<FarmGoldRecommendTag> list = new List<FarmGoldRecommendTag>();
		for (int i = 0; i < config.RecommendTagIdsLength; i++)
		{
			list.Add(ConfigFarmGoldRecommendTagById.GetConfig(config.RecommendTagIds(i), true).Value);
		}
		return list;
	}

	public InstanceDungeon GetInstanceConfig()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		return ConfigInstanceDungeonById.GetConfig(InstId, true).Value;
	}

	public int GetInstanceEntranceId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldActivity config = GetConfig();
		return config.EntranceId;
	}

	public void FinishLevelReward()
	{
		HasGetLevelReward = true;
	}

	public string GetMonsterTips()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		return ConfigMultiTextLang.GetLocalTextNew(instanceConfig.MonsterTips, (string)null);
	}

	public bool GetMonsterPreviewState()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon instanceConfig = GetInstanceConfig();
		return instanceConfig.MonsterPreviewLength > 0;
	}

	public void Phrase(int activityId, FarmGoldLevelPlayInfo data, int index)
	{
		Index = index;
		ActivityId = activityId;
		InstId = data.InstId;
		StartTime = data.StartTime;
		IsOpen = data.IsOpen;
		Point = data.Point;
		HasGetLevelReward = data.LevelRewardGet;
		LoadDifficultyState();
	}
}
