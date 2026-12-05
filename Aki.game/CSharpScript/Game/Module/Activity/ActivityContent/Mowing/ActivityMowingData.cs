using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Mowing;

public class ActivityMowingData : ActivityBaseData
{
	private List<IActivityRewardData>? MowingPointRewards;

	private List<IActivityRewardData>? MowingLevelRewards;

	private Dictionary<int, IActivityRewardData>? MowingPointRewardDict;

	private Dictionary<int, IActivityRewardData>? MowingLevelRewardDict;

	public Dictionary<int, HarvestLevelReward>? MowingLevelInfoDict;

	private (string, int) GetButtonTextByRewardTextAndSort(int state)
	{
		string text = "";
		int item = 0;
		switch (state)
		{
		case 0:
			text = "PrefabTextItem_1443074454_Text";
			item = 2;
			break;
		case 1:
			text = "CollectActivity_state_CanRecive";
			item = 1;
			break;
		case 2:
			text = "CollectActivity_state_recived";
			item = 3;
			break;
		}
		string item2 = "";
		if (text != "")
		{
			item2 = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? "";
		}
		return (item2, item);
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		if (data.HarvestActivity == null)
		{
			MowingPointRewards = new List<IActivityRewardData>();
			MowingLevelRewards = new List<IActivityRewardData>();
			return;
		}
		MowingPointRewards = new List<IActivityRewardData>();
		MowingLevelRewards = new List<IActivityRewardData>();
		MowingLevelRewardDict = new Dictionary<int, IActivityRewardData>();
		MowingPointRewardDict = new Dictionary<int, IActivityRewardData>();
		MowingLevelInfoDict = new Dictionary<int, HarvestLevelReward>();
		foreach (HarvestLevelReward harvestLevelReward in data.HarvestActivity.HarvestLevelRewards)
		{
			Nullable config = ConfigKillMonstersScoresByInstanceID.GetConfig(harvestLevelReward.Id, true);
			if (config.HasValue)
			{
				MowingLevelInfoDict[harvestLevelReward.Id] = harvestLevelReward;
				IActivityRewardData activityRewardData = CreateActivityRewardDataByLevel(harvestLevelReward, config.Value);
				MowingLevelRewardDict[harvestLevelReward.Id] = activityRewardData;
				MowingLevelRewards.Add(activityRewardData);
			}
		}
		foreach (HarvestPointReward harvestPointReward in data.HarvestActivity.HarvestPointRewards)
		{
			Nullable config2 = ConfigScoreRewardById.GetConfig(harvestPointReward.Id, true);
			if (config2.HasValue)
			{
				IActivityRewardData activityRewardData2 = CreateActivityRewardDataByPoint(harvestPointReward, config2.Value);
				MowingPointRewards.Add(activityRewardData2);
				MowingPointRewardDict[harvestPointReward.Id] = activityRewardData2;
			}
		}
		EventSystem.Instance.Emit(EEventName.ActivityViewRefreshCurrent, Id);
	}

	private IActivityRewardData CreateActivityRewardDataByPoint(HarvestPointReward pointReward, ScoreReward pointConf)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Expected I4, but got Unknown
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Expected I4, but got Unknown
		ActivityMowingController controller = (ActivityMowingController)ActivityManager.GetActivityController(Type);
		string item = GetButtonTextByRewardTextAndSort((int)pointReward.State).Item1;
		return new ActivityRewardData
		{
			Id = pointReward.Id,
			NameText = ConfigMultiTextLang.GetLocalTextNew(pointConf.Desc, (string)null),
			RewardList = GetRewardItems(pointConf.Reward).ToArray(),
			RewardButtonText = item,
			RewardState = (EActivityRewardState)pointReward.State,
			ClickFunction = () =>
			{
				controller.RequestGetPointReward(Id, pointReward.Id);
			}
		};
	}

	private IActivityRewardData CreateActivityRewardDataByLevel(HarvestLevelReward levelReward, KillMonstersScores levelConf)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Expected I4, but got Unknown
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected I4, but got Unknown
		ActivityMowingController controller = (ActivityMowingController)ActivityManager.GetActivityController(Type);
		string item = GetButtonTextByRewardTextAndSort((int)levelReward.State).Item1;
		return new ActivityRewardData
		{
			Id = levelReward.Id,
			NameText = ConfigMultiTextLang.GetLocalTextNew(levelConf.Desc, (string)null),
			RewardList = GetRewardItems(levelConf.Reward).ToArray(),
			RewardState = (EActivityRewardState)levelReward.State,
			RewardButtonText = item,
			ClickFunction = () =>
			{
				controller.RequestGetLevelReward(Id, levelConf.InstanceID, levelReward.Id);
			}
		};
	}

	private void RefreshText(IActivityRewardData data, string descId)
	{
		string item = GetButtonTextByRewardTextAndSort((int)data.RewardState).Item1;
		data.NameText = ConfigMultiTextLang.GetLocalTextNew(descId, (string)null);
		data.RewardButtonText = item;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsHaveRewardToGet())
		{
			return IsNewInstanceOpen();
		}
		return true;
	}

	public bool IsHaveRewardToGet()
	{
		foreach (IActivityRewardData mowingPointReward in MowingPointRewards)
		{
			if (mowingPointReward.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		foreach (IActivityRewardData mowingLevelReward in MowingLevelRewards)
		{
			if (mowingLevelReward.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsNewInstanceOpen()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (KeyValuePair<int, HarvestLevelReward> item in MowingLevelInfoDict)
		{
			HarvestLevelReward value = item.Value;
			bool flag = (double)value.StartTime <= TimeUtil.Instance.GetServerTime();
			if ((ActivityModel.Instance.GetActivityCacheData(Id, 0, value.Id, 0, 0) == 0) & flag)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadNewInstance()
	{
		foreach (KeyValuePair<int, HarvestLevelReward> item in MowingLevelInfoDict)
		{
			HarvestLevelReward value = item.Value;
			if ((double)value.StartTime <= TimeUtil.Instance.GetServerTime())
			{
				ActivityModel.Instance.SaveActivityData(Id, value.Id, 0, 0, 1);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private List<TItem> GetRewardItems(int dropId)
	{
		return RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
	}

	public string GetDesc()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		Activity value = LocalConfig.Value;
		return ConfigMultiTextLang.GetLocalTextNew(value.Desc, (string)null);
	}

	public List<IActivityRewardData> GetPointRewards()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (IActivityRewardData mowingPointReward in MowingPointRewards)
		{
			Nullable config = ConfigScoreRewardById.GetConfig(mowingPointReward.Id.GetValueOrDefault(), true);
			if (config.HasValue)
			{
				ScoreReward value = config.Value;
				RefreshText(mowingPointReward, value.Desc);
			}
		}
		MowingPointRewards.Sort(SortReward);
		return MowingPointRewards;
	}

	public List<IActivityRewardData> GetLevelRewards()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		foreach (IActivityRewardData mowingLevelReward in MowingLevelRewards)
		{
			Nullable config = ConfigKillMonstersScoresByInstanceID.GetConfig(mowingLevelReward.Id.GetValueOrDefault(), true);
			if (config.HasValue)
			{
				KillMonstersScores value = config.Value;
				RefreshText(mowingLevelReward, value.Desc);
			}
		}
		MowingLevelRewards.Sort(SortReward);
		return MowingLevelRewards;
	}

	private int SortReward(IActivityRewardData a, IActivityRewardData b)
	{
		int item = GetButtonTextByRewardTextAndSort((int)a.RewardState).Item2;
		int item2 = GetButtonTextByRewardTextAndSort((int)b.RewardState).Item2;
		if (item == item2)
		{
			return a.Id.GetValueOrDefault() - b.Id.GetValueOrDefault();
		}
		return item - item2;
	}

	public IActivityRewardViewData GetRewardViewData()
	{
		string tabTips = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("MowingTotalPoint", (string)null), new string[1] { GetTotalPoint().ToString() });
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			DataList = GetLevelRewards(),
			TabName = ConfigMultiTextLang.GetLocalTextNew("MowingLevelRewards", (string)null),
			TabTips = tabTips
		};
		ActivityRewardDataPage item2 = new ActivityRewardDataPage
		{
			DataList = GetPointRewards(),
			TabName = ConfigMultiTextLang.GetLocalTextNew("MowingPointRewards", (string)null),
			TabTips = tabTips
		};
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item, item2 },
			Source = EActivityRewardSource.Mowing
		};
	}

	public void SetLevelRewardStateToGot(int instanceId)
	{
		if (MowingLevelRewardDict.TryGetValue(instanceId, out IActivityRewardData value))
		{
			value.RewardState = EActivityRewardState.Claimed;
			string item = GetButtonTextByRewardTextAndSort(2).Item1;
			value.RewardState = EActivityRewardState.Claimed;
			value.RewardButtonText = item;
		}
	}

	public void SetPointRewardState(int id)
	{
		if (MowingPointRewardDict.TryGetValue(id, out IActivityRewardData value))
		{
			string item = GetButtonTextByRewardTextAndSort(2).Item1;
			value.RewardState = EActivityRewardState.Claimed;
			value.RewardButtonText = item;
		}
	}

	public int GetInstanceCurrentPoint(int instanceId)
	{
		if (MowingLevelInfoDict.TryGetValue(instanceId, out HarvestLevelReward value))
		{
			return value.Point;
		}
		return 0;
	}

	public void SetInstanceCurrentSelectedDiff(int instanceId, int diff)
	{
		if (MowingLevelInfoDict.TryGetValue(instanceId, out HarvestLevelReward value))
		{
			value.Diff = diff;
		}
	}

	public void UpdatePointRewards(HarvestActivityPointNotify notify)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		foreach (HarvestPointReward item in notify.HarvestPointReward)
		{
			Nullable config = ConfigScoreRewardById.GetConfig(item.Id, true);
			if (config.HasValue)
			{
				IActivityRewardData activityRewardData = CreateActivityRewardDataByPoint(item, config.Value);
				if (MowingPointRewardDict.TryGetValue(item.Id, out IActivityRewardData value))
				{
					value.RewardButtonText = activityRewardData.RewardButtonText;
					value.RewardState = activityRewardData.RewardState;
				}
			}
		}
	}

	public void UpdateLevelRewards(HarvestActivityLevelNotify notify)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		foreach (HarvestLevelReward harvestLevelReward in notify.HarvestLevelRewards)
		{
			if (MowingLevelInfoDict.TryGetValue(harvestLevelReward.Id, out HarvestLevelReward _))
			{
				MowingLevelInfoDict[harvestLevelReward.Id] = harvestLevelReward;
				IActivityRewardData activityRewardData = CreateActivityRewardDataByLevel(harvestLevelReward, ConfigKillMonstersScoresByInstanceID.GetConfig(harvestLevelReward.Id, true).Value);
				if (MowingLevelRewardDict.TryGetValue(harvestLevelReward.Id, out IActivityRewardData value2))
				{
					value2.RewardState = activityRewardData.RewardState;
					value2.RewardButtonText = activityRewardData.RewardButtonText;
				}
			}
		}
	}

	public int GetLevelDiffIndex(int instanceId)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		if (!MowingLevelInfoDict.TryGetValue(instanceId, out HarvestLevelReward value))
		{
			Log.Instance.Error((ELogModule)199, (ELogAuthor)50, "当前[击杀积分|KillMonstersScores]没有割草活动副本数据", default(ReadOnlySpan<(string, object)>));
			return 0;
		}
		KillMonstersScores value2 = ConfigKillMonstersScoresByInstanceID.GetConfig(instanceId, true).Value;
		int num = Array.IndexOf(value2.GetDifficultyOptionsArray() ?? Array.Empty<int>(), value.Diff);
		if (num < 0)
		{
			return 0;
		}
		return num;
	}

	public int GetLevelDiffRecommendLevel(int instanceId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (!MowingLevelInfoDict.TryGetValue(instanceId, out HarvestLevelReward value))
		{
			return 0;
		}
		Nullable config = ConfigTakeWeedsDifficultyById.GetConfig(value.Diff, true);
		if (!config.HasValue)
		{
			return 0;
		}
		TakeWeedsDifficulty valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.RecommendedLevel;
	}

	public int GetTotalPoint()
	{
		int num = 0;
		foreach (KeyValuePair<int, HarvestLevelReward> item in MowingLevelInfoDict)
		{
			num += item.Value.Point;
		}
		return num;
	}

	public int GetLevelMaxPoint(int instanceId)
	{
		if (!MowingLevelInfoDict.TryGetValue(instanceId, out HarvestLevelReward value))
		{
			return 0;
		}
		return value.Point;
	}

	public bool GetActivityLevelUnlockState(int levelId)
	{
		if (!MowingLevelInfoDict.TryGetValue(levelId, out HarvestLevelReward value))
		{
			return false;
		}
		return (double)value.StartTime <= TimeUtil.Instance.GetServerTime();
	}

	public string GetActivityLevelCountdownText(int levelId)
	{
		if (!MowingLevelInfoDict.TryGetValue(levelId, out HarvestLevelReward value))
		{
			return "";
		}
		double num = (double)value.StartTime - TimeUtil.Instance.GetServerTime();
		if (num <= 0.0)
		{
			return "";
		}
		return GetRemainTime(num);
	}

	private string GetRemainTime(double cdTime)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		double num = Math.Max(cdTime, TimeUtil.Instance.Minute);
		(ETimeType, ETimeType) questLockTimeTypeData = GetQuestLockTimeTypeData(num);
		string text = TimeUtil.Instance.GetCountDownDataFormat2(num, questLockTimeTypeData.Item1, questLockTimeTypeData.Item2).CountDownText ?? "";
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("ActivityMowing_UnlockCondition", (string)null), new string[1] { text });
	}

	private (ETimeType, ETimeType) GetQuestLockTimeTypeData(double remainTime)
	{
		if (remainTime > 86400.0)
		{
			return ((ETimeType)3, (ETimeType)3);
		}
		if (remainTime > 3600.0)
		{
			return ((ETimeType)2, (ETimeType)2);
		}
		return ((ETimeType)1, (ETimeType)1);
	}
}
