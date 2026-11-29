using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class MowingTowerData : ActivityBaseData
{
	private readonly Dictionary<int, List<IActivityRewardData>> CurrentLevelRewardInfoMap = new Dictionary<int, List<IActivityRewardData>>();

	private bool NewOpenMowingTowerState;

	private bool NeedShowNewUnlock;

	private readonly Dictionary<int, MowingTowerLevelDetailInfo> CurrentLevelInfoMap = new Dictionary<int, MowingTowerLevelDetailInfo>();

	private ActivityData? CurrentData;

	protected override void PhraseEx(ActivityData data)
	{
		CurrentLevelInfoMap.Clear();
		CurrentLevelRewardInfoMap.Clear();
		PhraseLevelInfo((IEnumerable<MowTowerLevelsInfo>)data.MowTowerActivityInfo.MowTowerLevelInfos);
		CheckIfNewMowingTowerOpen();
		PhraseRewardInfo((IEnumerable<MowTowerLevelsInfo>)data.MowTowerActivityInfo.MowTowerLevelInfos);
		CurrentData = data;
		EventSystem.Instance.Emit(EEventName.RefreshMowingTowerData);
		EventSystem.Instance.Emit(EEventName.RefreshMowingTowerRewardRedDot, Id);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void RebuildData()
	{
		if (CurrentData != null)
		{
			PhraseEx(CurrentData);
		}
	}

	public void PhraseRewardInfo(IEnumerable<MowTowerLevelsInfo> levelData)
	{
		foreach (MowTowerLevelsInfo levelDatum in levelData)
		{
			List<IActivityRewardData> value = CreateLevelReward(levelDatum.LevelsId, levelDatum);
			CurrentLevelRewardInfoMap[levelDatum.LevelsId] = value;
		}
	}

	public void PhraseLevelInfo(IEnumerable<MowTowerLevelsInfo> data)
	{
		foreach (MowTowerLevelsInfo datum in data)
		{
			if (!CurrentLevelInfoMap.TryGetValue(datum.LevelsId, out MowingTowerLevelDetailInfo value))
			{
				value = new MowingTowerLevelDetailInfo();
			}
			value.Phrase(Id, datum);
			CurrentLevelInfoMap[datum.LevelsId] = value;
			List<IActivityRewardData> value2 = CreateLevelReward(value.GetId(), datum);
			CurrentLevelRewardInfoMap[value.GetId()] = value2;
		}
		if (CurrentData != null)
		{
			CurrentData.MowTowerActivityInfo.MowTowerLevelInfos.Clear();
			CurrentData.MowTowerActivityInfo.MowTowerLevelInfos.AddRange(data);
		}
	}

	public MowingTowerLevelDetailInfo? GetMowingTowerLevelDetailInfoById(int levelsId)
	{
		foreach (KeyValuePair<int, MowingTowerLevelDetailInfo> item in CurrentLevelInfoMap)
		{
			MowingTowerLevelDetailInfo value = item.Value;
			if (value.GetId() == levelsId)
			{
				return value;
			}
		}
		return null;
	}

	public MowingTowerLevelDetailInfo[] GetMowingTowerLevelDetailInfo()
	{
		MowingTowerLevelDetailInfo[] array = new MowingTowerLevelDetailInfo[CurrentLevelInfoMap.Count];
		CurrentLevelInfoMap.Values.CopyTo(array, 0);
		return array;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetPreGuideQuestFinishState())
		{
			if (!NewOpenMowingTowerState)
			{
				return GetIfCanTakeReward();
			}
			return true;
		}
		return false;
	}

	public bool GetNewUnlockState()
	{
		return NeedShowNewUnlock;
	}

	private bool GetIfCanTakeReward()
	{
		foreach (KeyValuePair<int, List<IActivityRewardData>> item in CurrentLevelRewardInfoMap)
		{
			foreach (IActivityRewardData item2 in item.Value)
			{
				if (item2.RewardState == EActivityRewardState.Enable)
				{
					return true;
				}
			}
		}
		return false;
	}

	private bool GetIfCanTakeRewardByLevelId(int levelId)
	{
		if (!CurrentLevelRewardInfoMap.TryGetValue(levelId, out List<IActivityRewardData> value))
		{
			return false;
		}
		foreach (IActivityRewardData item in value)
		{
			if (item.Id == levelId && item.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}

	public void CheckIfNewMowingTowerOpen()
	{
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, Id, 0, 0);
		int currentOpenBossNum = GetCurrentOpenBossNum();
		NewOpenMowingTowerState = currentOpenBossNum > activityCacheData;
		int activityCacheData2 = ActivityModel.Instance.GetActivityCacheData(Id, 0, Id, 100, 0);
		NeedShowNewUnlock = currentOpenBossNum > activityCacheData2;
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public int GetCurrentCheckBuffIndex()
	{
		int result = 0;
		MowingTowerLevelDetailInfo[] mowingTowerLevelDetailInfo = GetMowingTowerLevelDetailInfo();
		int num = mowingTowerLevelDetailInfo.Length;
		for (int i = 0; i < num; i++)
		{
			if (mowingTowerLevelDetailInfo[i].GetUnLockState())
			{
				result = i;
			}
		}
		return result;
	}

	private int GetCurrentOpenBossNum()
	{
		int num = 0;
		MowingTowerLevelDetailInfo[] mowingTowerLevelDetailInfo = GetMowingTowerLevelDetailInfo();
		for (int i = 0; i < mowingTowerLevelDetailInfo.Length; i++)
		{
			if (mowingTowerLevelDetailInfo[i].GetUnLockState())
			{
				num++;
			}
		}
		return num;
	}

	public void CacheNewUnlock()
	{
		NeedShowNewUnlock = false;
		int currentOpenBossNum = GetCurrentOpenBossNum();
		ActivityModel.Instance.SaveActivityData(Id, Id, 100, 0, currentOpenBossNum);
		CheckIfNewMowingTowerOpen();
	}

	public void CacheCurrentOpenBossNum()
	{
		int currentOpenBossNum = GetCurrentOpenBossNum();
		ActivityModel.Instance.SaveActivityData(Id, Id, 0, 0, currentOpenBossNum);
		CheckIfNewMowingTowerOpen();
	}

	public bool EntranceRedDot()
	{
		return GetExDataRedPointShowState();
	}

	public bool HaveRewardCanTake()
	{
		return GetIfCanTakeReward();
	}

	public bool HaveLevelRewardCanTake(int levelId)
	{
		return GetIfCanTakeRewardByLevelId(levelId);
	}

	public int GetFullScore()
	{
		int num = 0;
		foreach (KeyValuePair<int, MowingTowerLevelDetailInfo> item in CurrentLevelInfoMap)
		{
			MowingTowerLevelDetailInfo value = item.Value;
			num += value.GetScore();
		}
		return num;
	}

	private string GetButtonText(int state)
	{
		string result = "";
		switch (state)
		{
		case 0:
			result = "PrefabTextItem_1443074454_Text";
			break;
		case 1:
			result = "CollectActivity_state_CanRecive";
			break;
		case 2:
			result = "CollectActivity_state_recived";
			break;
		}
		return result;
	}

	private List<TItem> GetRewardItems(int dropId)
	{
		List<TItem> list = new List<TItem>();
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(dropId);
		if (dropPackagePreview != null)
		{
			foreach (KeyValuePair<int, int> item in dropPackagePreview)
			{
				list.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
			}
		}
		return list;
	}

	private List<IActivityRewardData> CreateLevelReward(int levelId, MowTowerLevelsInfo levelData)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Expected I4, but got Unknown
		//IL_0131: Unknown result type (might be due to invalid IL or missing references)
		//IL_0136: Unknown result type (might be due to invalid IL or missing references)
		//IL_0151: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Expected I4, but got Unknown
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		int[] array = new int[levelData.LevelRewardStatus.Keys.Count];
		levelData.LevelRewardStatus.Keys.CopyTo(array, 0);
		for (int i = 0; i < array.Length; i++)
		{
			int num = array[i];
			Nullable config = MowingTowerConfig.Instance.GetMowingTowerRewardById(num);
			if (config.HasValue)
			{
				MowTowerRewardStatus val = levelData.LevelRewardStatus[num];
				MowTowerRewardRe value = config.Value;
				int score = value.Score;
				int capturedIndex = i;
				ActivityRewardData activityRewardData = new ActivityRewardData();
				activityRewardData.Id = levelId;
				value = config.Value;
				activityRewardData.NameText = ConfigMultiTextLang.GetLocalTextNew(value.LevelRewardDesc, (string)null);
				activityRewardData.NameTextArgs = new string[2]
				{
					score.ToString() ?? "",
					(levelData.FirstScore + levelData.SecondScore).ToString() ?? ""
				};
				activityRewardData.RewardState = (EActivityRewardState)val;
				activityRewardData.ClickFunction = () =>
				{
					//IL_0016: Unknown result type (might be due to invalid IL or missing references)
					//IL_001b: Unknown result type (might be due to invalid IL or missing references)
					//IL_0029: Unknown result type (might be due to invalid IL or missing references)
					//IL_002e: Unknown result type (might be due to invalid IL or missing references)
					MowingTowerController instance = MowingTowerController.Instance;
					int id = Id;
					MowTowerRewardRe value2 = config.Value;
					int id2 = value2.Id;
					value2 = config.Value;
					instance.RequestGetMowingTowerLevelReward(id, id2, value2.MowTowerLevelsId, capturedIndex);
				};
				value = config.Value;
				activityRewardData.RewardList = GetRewardItems(value.RewardId).ToArray();
				activityRewardData.RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)val), (string)null);
				ActivityRewardData item = activityRewardData;
				list.Add(item);
			}
		}
		return list;
	}

	public List<IActivityRewardData> GetRewardByLevelId(int? levelId = null)
	{
		if (CurrentLevelRewardInfoMap.TryGetValue(levelId.GetValueOrDefault(), out List<IActivityRewardData> value))
		{
			return value;
		}
		return new List<IActivityRewardData>();
	}

	public void SetRewardStateClaimed(int levelId, int index)
	{
		if (CurrentLevelRewardInfoMap.TryGetValue(levelId, out List<IActivityRewardData> value) && index < value.Count)
		{
			IActivityRewardData activityRewardData = value[index];
			if (activityRewardData != null)
			{
				activityRewardData.RewardState = EActivityRewardState.Claimed;
			}
		}
	}
}
