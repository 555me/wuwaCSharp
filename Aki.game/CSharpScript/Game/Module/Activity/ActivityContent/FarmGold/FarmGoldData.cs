using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Reward;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;

public class FarmGoldData : ActivityBaseData
{
	[StaticVariableRuleIgnore]
	public static int CurrentSelectEntranceId;

	private List<int> FinishPointList = new List<int>();

	private List<IActivityRewardData> CurrentScoreRewardInfo = new List<IActivityRewardData>();

	private List<FarmGoldLevelData> CurrentLevelData = new List<FarmGoldLevelData>();

	private List<IActivityRewardData> CurrentLevelRewardInfo = new List<IActivityRewardData>();

	private ActivityData? CurrentData;

	protected override void PhraseEx(ActivityData data)
	{
		CurrentData = data;
		FinishPointList = new List<int>((IEnumerable<int>)data.FarmGoldInfo.PointsRewardGet);
		PhraseLevelData(data.FarmGoldInfo.LevelPlayTasks);
		PhraseRewardInfo();
	}

	public void AddFinishPointId(List<int> ids)
	{
		foreach (int id in ids)
		{
			if (!FinishPointList.Contains(id))
			{
				ActivityData? currentData = CurrentData;
				if (currentData != null)
				{
					currentData.FarmGoldInfo.PointsRewardGet.Add(id);
				}
				FinishPointList.Add(id);
			}
		}
	}

	public void FinishLevelReward(List<int> instIds)
	{
		foreach (int instId in instIds)
		{
			GetLevelInfoByInstId(instId)?.FinishLevelReward();
			ActivityData? currentData = CurrentData;
			object obj;
			if (currentData == null)
			{
				obj = null;
			}
			else
			{
				FarmGoldInfo farmGoldInfo = currentData.FarmGoldInfo;
				obj = ((farmGoldInfo != null) ? farmGoldInfo.LevelPlayTasks : null);
			}
			if (obj == null)
			{
				continue;
			}
			foreach (FarmGoldLevelPlayInfo levelPlayTask in CurrentData.FarmGoldInfo.LevelPlayTasks)
			{
				if (levelPlayTask.InstId == instId)
				{
					levelPlayTask.LevelRewardGet = true;
					break;
				}
			}
		}
	}

	public List<int> GetAllCanClaimLevelRewardIds()
	{
		List<int> list = new List<int>();
		foreach (FarmGoldLevelData currentLevelDatum in CurrentLevelData)
		{
			if (!currentLevelDatum.GetHasGetLevelReward() && currentLevelDatum.GetIfPassLevel())
			{
				list.Add(currentLevelDatum.GetInstId());
			}
		}
		return list;
	}

	public List<int> GetAllCanClaimScoreRewardIds()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		int currentFullScore = GetCurrentFullScore();
		foreach (FarmGoldScore item in FarmGoldConfig.Instance.GetScoreConfigByActivityId(Id))
		{
			FarmGoldScore current = item;
			if (!FinishPointList.Contains(current.Id) && currentFullScore >= current.Score)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public int GetCurrentFullScore()
	{
		int num = 0;
		foreach (FarmGoldLevelData currentLevelDatum in CurrentLevelData)
		{
			num += currentLevelDatum.GetPoint();
		}
		return num;
	}

	public void PhraseLevelData(RepeatedField<FarmGoldLevelPlayInfo> data)
	{
		CurrentLevelData = new List<FarmGoldLevelData>();
		CurrentLevelRewardInfo = new List<IActivityRewardData>();
		for (int i = 0; i < data.Count; i++)
		{
			FarmGoldLevelPlayInfo data2 = data[i];
			FarmGoldLevelData farmGoldLevelData = new FarmGoldLevelData();
			farmGoldLevelData.Phrase(Id, data2, i);
			SetDifficultyFromPreviousLevel(farmGoldLevelData, i);
			CurrentLevelData.Add(farmGoldLevelData);
			IActivityRewardData item = CreateLevelReward(farmGoldLevelData);
			CurrentLevelRewardInfo.Add(item);
		}
	}

	private void SetDifficultyFromPreviousLevel(FarmGoldLevelData levelData, int index)
	{
		if (!levelData.HasSelectDifficult && index > 0)
		{
			FarmGoldLevelData levelDataByIndex = GetLevelDataByIndex(index - 1);
			if (levelDataByIndex != null)
			{
				levelData.SetDifficult(levelDataByIndex.GetSelectDifficult());
			}
		}
	}

	public void RestoreDifficultySettings()
	{
		for (int i = 0; i < CurrentLevelData.Count; i++)
		{
			FarmGoldLevelData levelData = CurrentLevelData[i];
			SetDifficultyFromPreviousLevel(levelData, i);
		}
	}

	public void RefreshLevelData(FarmGoldLevelPlayInfo data)
	{
		ActivityData? currentData = CurrentData;
		object obj;
		if (currentData == null)
		{
			obj = null;
		}
		else
		{
			FarmGoldInfo farmGoldInfo = currentData.FarmGoldInfo;
			obj = ((farmGoldInfo != null) ? farmGoldInfo.LevelPlayTasks : null);
		}
		if (obj != null)
		{
			foreach (FarmGoldLevelPlayInfo levelPlayTask in CurrentData.FarmGoldInfo.LevelPlayTasks)
			{
				if (levelPlayTask.InstId == data.InstId)
				{
					levelPlayTask.Point = data.Point;
					levelPlayTask.LevelRewardGet = data.LevelRewardGet;
					break;
				}
			}
		}
		FarmGoldLevelData farmGoldLevelData = null;
		int index = -1;
		for (int i = 0; i < CurrentLevelData.Count; i++)
		{
			if (CurrentLevelData[i].GetInstId() == data.InstId)
			{
				farmGoldLevelData = CurrentLevelData[i];
				index = i;
				break;
			}
		}
		if (farmGoldLevelData != null)
		{
			ActivityData? currentData2 = CurrentData;
			object obj2;
			if (currentData2 == null)
			{
				obj2 = null;
			}
			else
			{
				FarmGoldInfo farmGoldInfo2 = currentData2.FarmGoldInfo;
				obj2 = ((farmGoldInfo2 != null) ? farmGoldInfo2.LevelPlayTasks : null);
			}
			if (obj2 != null)
			{
				farmGoldLevelData.Phrase(Id, data, index);
				PhraseLevelData(CurrentData.FarmGoldInfo.LevelPlayTasks);
			}
		}
	}

	public void PhraseRewardInfo()
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		CurrentScoreRewardInfo = new List<IActivityRewardData>();
		int currentFullScore = GetCurrentFullScore();
		foreach (FarmGoldScore item2 in FarmGoldConfig.Instance.GetScoreConfigByActivityId(Id))
		{
			FarmGoldScore current = item2;
			IActivityRewardData item = CreateScoreReward(current.Id, FinishPointList, currentFullScore);
			CurrentScoreRewardInfo.Add(item);
		}
		EventSystem.Instance.Emit(EEventName.FarmGoldRefreshRewardRedDot, Id);
	}

	private IActivityRewardData CreateLevelReward(FarmGoldLevelData levelData)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldActivity config = levelData.GetConfig();
		bool hasGetLevelReward = levelData.GetHasGetLevelReward();
		bool flag = levelData.GetPoint() >= config.PassScore;
		EActivityRewardState eActivityRewardState = (hasGetLevelReward ? EActivityRewardState.Claimed : (flag ? EActivityRewardState.Enable : EActivityRewardState.Disabled));
		FarmGoldController controller = FarmGoldController.Instance;
		return new ActivityRewardData
		{
			Id = config.Id,
			NameText = ConfigMultiTextLang.GetLocalTextNew(config.LevelRewardDesc, (string)null),
			RewardState = eActivityRewardState,
			ClickFunction = () =>
			{
				List<int> allCanClaimLevelRewardIds = GetAllCanClaimLevelRewardIds();
				if (allCanClaimLevelRewardIds.Count > 0)
				{
					controller.RequestFarmGoldLevelPlay(Id, allCanClaimLevelRewardIds);
				}
			},
			RewardList = GetRewardItems(config.RewardId).ToArray(),
			RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)eActivityRewardState), (string)null)
		};
	}

	private IActivityRewardData CreateScoreReward(int scoreId, List<int> finishGetIdList, int currentPoint)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreConfigById = FarmGoldConfig.Instance.GetScoreConfigById(scoreId);
		if (!scoreConfigById.HasValue)
		{
			return new ActivityRewardData
			{
				NameText = "",
				RewardState = EActivityRewardState.Disabled
			};
		}
		FarmGoldScore value = scoreConfigById.Value;
		string nameText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FarmGoldFullScoreTips", (string)null), new string[1] { value.Score.ToString() });
		EActivityRewardState eActivityRewardState = (finishGetIdList.Contains(scoreId) ? EActivityRewardState.Claimed : ((currentPoint >= value.Score) ? EActivityRewardState.Enable : EActivityRewardState.Disabled));
		FarmGoldController controller = FarmGoldController.Instance;
		return new ActivityRewardData
		{
			Id = value.RewardId,
			NameText = nameText,
			RewardState = eActivityRewardState,
			ClickFunction = () =>
			{
				List<int> allCanClaimScoreRewardIds = GetAllCanClaimScoreRewardIds();
				if (allCanClaimScoreRewardIds.Count > 0)
				{
					controller.RequestFarmGoldPoint(Id, allCanClaimScoreRewardIds);
				}
			},
			RewardList = GetRewardItems(value.RewardId).ToArray(),
			RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)eActivityRewardState), (string)null)
		};
	}

	private string GetButtonText(int state)
	{
		return state switch
		{
			0 => "PrefabTextItem_1443074454_Text", 
			1 => "CollectActivity_state_CanRecive", 
			2 => "CollectActivity_state_recived", 
			_ => "", 
		};
	}

	private List<TItem> GetRewardItems(int dropId)
	{
		return RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetPreGuideQuestFinishState())
		{
			if (!GetIfCanTakeReward())
			{
				return IfHaveNewLevel();
			}
			return true;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (CurrentData == null)
		{
			return false;
		}
		foreach (IActivityRewardData item in CurrentScoreRewardInfo)
		{
			if (item.RewardState != EActivityRewardState.Claimed)
			{
				return false;
			}
		}
		foreach (IActivityRewardData item2 in CurrentLevelRewardInfo)
		{
			if (item2.RewardState != EActivityRewardState.Claimed)
			{
				return false;
			}
		}
		return true;
	}

	private bool IfHaveNewLevel()
	{
		foreach (FarmGoldLevelData currentLevelDatum in CurrentLevelData)
		{
			if (currentLevelDatum.GetNewOpenState())
			{
				return true;
			}
		}
		return false;
	}

	private bool GetIfCanTakeReward()
	{
		foreach (IActivityRewardData item in CurrentScoreRewardInfo)
		{
			if (item.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		foreach (IActivityRewardData item2 in CurrentLevelRewardInfo)
		{
			if (item2.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}

	public bool EntranceRedDot()
	{
		return GetExDataRedPointShowState();
	}

	private int SortRewardCompare(IActivityRewardData a, IActivityRewardData b)
	{
		int rewardSort = GetRewardSort(b);
		int rewardSort2 = GetRewardSort(a);
		if (rewardSort == rewardSort2)
		{
			return a.Id.GetValueOrDefault() - b.Id.GetValueOrDefault();
		}
		return rewardSort - rewardSort2;
	}

	public void RebuildData()
	{
		if (CurrentData != null)
		{
			PhraseEx(CurrentData);
		}
	}

	public IActivityRewardViewData GetRewardPopUpViewData()
	{
		RebuildData();
		return GetRewardViewData();
	}

	public (int ClaimedNum, int TotalNum) GetAllRewardClaimedAndTotalNum()
	{
		int num = 0;
		int num2 = 0;
		foreach (IActivityRewardData item in CurrentLevelRewardInfo)
		{
			num2++;
			if (item.RewardState == EActivityRewardState.Claimed)
			{
				num++;
			}
		}
		foreach (IActivityRewardData item2 in CurrentScoreRewardInfo)
		{
			num2++;
			if (item2.RewardState == EActivityRewardState.Claimed)
			{
				num++;
			}
		}
		return (ClaimedNum: num, TotalNum: num2);
	}

	public string GetScoreDesc()
	{
		return GetCurrentFullScore().ToString();
	}

	public IActivityRewardViewData GetRewardViewData()
	{
		string tabTips = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FarmGoldFullPoint", (string)null), new string[1] { GetCurrentFullScore().ToString() });
		List<IActivityRewardData> list = new List<IActivityRewardData>(CurrentLevelRewardInfo);
		ManualSort(list, SortLevelRewardCompare);
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			DataList = list,
			TabName = ConfigMultiTextLang.GetLocalTextNew("FarmGoldLevelRewardText", (string)null),
			TabTips = " "
		};
		List<IActivityRewardData> list2 = new List<IActivityRewardData>(CurrentScoreRewardInfo);
		ManualSort(list2, SortRewardCompare);
		ActivityRewardDataPage item2 = new ActivityRewardDataPage
		{
			DataList = list2,
			TabName = ConfigMultiTextLang.GetLocalTextNew("FarmGoldScoreRewardText", (string)null),
			TabTips = tabTips
		};
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item, item2 },
			Source = EActivityRewardSource.FarmGold
		};
	}

	private static void ManualSort(List<IActivityRewardData> list, Comparison<IActivityRewardData> comparer)
	{
		for (int i = 0; i < list.Count - 1; i++)
		{
			for (int j = i + 1; j < list.Count; j++)
			{
				if (comparer(list[i], list[j]) > 0)
				{
					IActivityRewardData value = list[i];
					list[i] = list[j];
					list[j] = value;
				}
			}
		}
	}

	private int SortLevelRewardCompare(IActivityRewardData a, IActivityRewardData b)
	{
		int rewardSort = GetRewardSort(a);
		int rewardSort2 = GetRewardSort(b);
		if (rewardSort == rewardSort2)
		{
			return a.Id.GetValueOrDefault() - b.Id.GetValueOrDefault();
		}
		return rewardSort2 - rewardSort;
	}

	private int GetRewardSort(IActivityRewardData data)
	{
		return data.RewardState switch
		{
			EActivityRewardState.Disabled => 2, 
			EActivityRewardState.Enable => 3, 
			EActivityRewardState.Claimed => 1, 
			_ => 4, 
		};
	}

	public FarmGoldLevelData? GetLevelInfoByInstId(int instId)
	{
		foreach (FarmGoldLevelData currentLevelDatum in CurrentLevelData)
		{
			if (currentLevelDatum.GetInstId() == instId)
			{
				return currentLevelDatum;
			}
		}
		return null;
	}

	public bool HaveRewardCanTake()
	{
		return GetIfCanTakeReward();
	}

	public void SaveOpenState(int instId)
	{
		GetLevelInfoByInstId(instId)?.SaveOpenState();
	}

	public bool GetInsOpenState(int instanceId)
	{
		return GetLevelInfoByInstId(instanceId)?.GetNewOpenState() ?? false;
	}

	public string GetInsUnlockState(int instanceId)
	{
		return GetLevelInfoByInstId(instanceId)?.GetUnlockTimeText() ?? "";
	}

	public string GetInsUnlockText(int instanceId)
	{
		return GetLevelInfoByInstId(instanceId)?.GetUnlockTimeText() ?? "";
	}

	public List<FarmGoldLevelData> GetAllLevelData()
	{
		return CurrentLevelData;
	}

	public FarmGoldLevelData? GetLevelDataByIndex(int index)
	{
		if (index < 0 || index >= CurrentLevelData.Count)
		{
			return null;
		}
		return CurrentLevelData[index];
	}

	public string GetLevelNameTextByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetNameText() ?? "";
	}

	public string GetLevelDescTextByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetDescText() ?? "";
	}

	public List<int> GetLevelRecommendElementByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetRecommendElement() ?? new List<int>();
	}

	public string GetLevelSubTitleTextByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetSubTitleText() ?? "";
	}

	public bool GetLevelLockStateByIndex(int index)
	{
		FarmGoldLevelData levelDataByIndex = GetLevelDataByIndex(index);
		if (levelDataByIndex != null)
		{
			return !levelDataByIndex.GetIsOpen();
		}
		return false;
	}

	public int GetLevelInstanceDungeonIdByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetInstId() ?? 0;
	}

	public string GetLevelUnlockTextByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetUnlockTimeText() ?? "";
	}

	public bool GetLevelFinishStateByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetFinishState() ?? false;
	}

	public int GetLevelRecommendLevelByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetRecommendLevel() ?? 0;
	}

	public bool GetLevelRedDotStateByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetRedDotState() ?? false;
	}

	public int GetLevelDifficultIndexByIndex(int index)
	{
		FarmGoldLevelData levelDataByIndex = GetLevelDataByIndex(index);
		if (levelDataByIndex != null)
		{
			return levelDataByIndex.GetSelectDifficultIndex();
		}
		if (index > 0)
		{
			levelDataByIndex = GetLevelDataByIndex(index - 1);
			if (levelDataByIndex != null)
			{
				return levelDataByIndex.GetSelectDifficultIndex();
			}
		}
		return 1;
	}

	public string GetLevelBgByIndex(int index)
	{
		return GetLevelDataByIndex(index)?.GetInstanceBg() ?? "";
	}

	public string GetDifficultTogText(int difficultId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldDifficulty farmGoldDifficultById = FarmGoldConfig.Instance.GetFarmGoldDifficultById(difficultId);
		string text = ConfigMultiTextLang.GetLocalTextNew(farmGoldDifficultById.Desc, (string)null) ?? "";
		string text2 = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FarmGoldPointMultiply", (string)null) ?? "", new string[1] { (farmGoldDifficultById.Magnification / 100).ToString() });
		return text + "•" + text2;
	}

	public string GetDifficultTitle(int difficultId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldDifficulty farmGoldDifficultById = FarmGoldConfig.Instance.GetFarmGoldDifficultById(difficultId);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(farmGoldDifficultById.Desc, (string)null);
		string text = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("FarmGoldPointMultiply", (string)null) ?? "", new string[1] { (farmGoldDifficultById.Magnification / 100).ToString() });
		return localTextNew + "•" + text;
	}

	public int GetDifficultRecommendLevel(int difficultId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FarmGoldDifficulty farmGoldDifficultById = FarmGoldConfig.Instance.GetFarmGoldDifficultById(difficultId);
		return farmGoldDifficultById.RecommendedLevel;
	}

	public void SetInsDifficult(int instId, int difficult)
	{
		GetLevelInfoByInstId(instId)?.SetDifficult(difficult);
	}

	public void SaveLevelBattleSelectRolesAndTags(int instId, IReadOnlyList<int> selectRoleList, IReadOnlyList<int> tags)
	{
		for (int i = 0; i < selectRoleList.Count; i++)
		{
			ActivityModel.Instance.SaveActivityData(Id, 2, instId, i, selectRoleList[i]);
		}
		for (int j = 0; j < tags.Count; j++)
		{
			ActivityModel.Instance.SaveActivityData(Id, 3, instId, j, tags[j]);
		}
	}

	public (List<int> roldIds, List<int> tags) GetBattleSelectRolesAndTags(int instId)
	{
		List<int> list = new List<int>();
		for (int i = 0; i < 3; i++)
		{
			int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, 2, instId, i);
			list.Add(activityCacheData);
		}
		List<int> list2 = new List<int>();
		for (int j = 0; j < 3; j++)
		{
			int activityCacheData2 = ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, instId, j);
			list2.Add(activityCacheData2);
		}
		return (roldIds: list, tags: list2);
	}
}
