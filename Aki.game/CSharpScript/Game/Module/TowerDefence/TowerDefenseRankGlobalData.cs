using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.TowerDefence;

public class TowerDefenseRankGlobalData
{
	private bool IsOpenAnonymousNameInternal;

	private Dictionary<int, List<TowerDefenseRankItemData>> AllSinglePassDataMap = new Dictionary<int, List<TowerDefenseRankItemData>>();

	private List<TowerDefenseRankItemData> SinglePassDataList = new List<TowerDefenseRankItemData>();

	private Dictionary<int, List<TowerDefenseRankItemData>> AllMultiPassDataMap = new Dictionary<int, List<TowerDefenseRankItemData>>();

	private List<TowerDefenseRankItemData> MultiPassDataList = new List<TowerDefenseRankItemData>();

	private Dictionary<int, TowerDefenseRankItemData> AllOwnSinglePassDataMap = new Dictionary<int, TowerDefenseRankItemData>();

	private Dictionary<int, TowerDefenseRankItemData> AllOwnMultiPassData = new Dictionary<int, TowerDefenseRankItemData>();

	private TowerDefenseRankItemData OwnSinglePassData;

	private TowerDefenseRankItemData OwnMultiPassData;

	public bool IsOpenAnonymousName => IsOpenAnonymousNameInternal;

	public void SetIsOpenAnonymousName(bool isOpen)
	{
		IsOpenAnonymousNameInternal = isOpen;
	}

	private int SortNormalPassData(TowerDefenseRankItemData aData, TowerDefenseRankItemData bData)
	{
		return bData.PassScore - aData.PassScore;
	}

	private int SortDifficultPassData(TowerDefenseRankItemData aData, TowerDefenseRankItemData bData)
	{
		return aData.PassScore - bData.PassScore;
	}

	private void RefreshPassDataRank(int instanceId, List<TowerDefenseRankItemData> allDataList, List<TowerDefenseRankItemData> refDataList)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
		Comparison<TowerDefenseRankItemData> comparison = (value.IsDifficult ? new Comparison<TowerDefenseRankItemData>(SortDifficultPassData) : new Comparison<TowerDefenseRankItemData>(SortNormalPassData));
		refDataList.Clear();
		int towerDefenseRankListSize = InstanceDungeonConfig.Instance.GetTowerDefenseRankListSize();
		allDataList.Sort(comparison);
		int num = 0;
		int num2 = 0;
		for (int i = 0; i < allDataList.Count && i < towerDefenseRankListSize; i++)
		{
			TowerDefenseRankItemData towerDefenseRankItemData = allDataList[i];
			if (towerDefenseRankItemData.IsEmpty)
			{
				continue;
			}
			if (i == 0)
			{
				num++;
				num2 = towerDefenseRankItemData.PassScore;
			}
			else
			{
				value = towerDefenseInstanceByInstance.Value;
				if (value.IsDifficult ? (towerDefenseRankItemData.PassScore > num2) : (towerDefenseRankItemData.PassScore < num2))
				{
					num++;
					num2 = towerDefenseRankItemData.PassScore;
				}
			}
			towerDefenseRankItemData.Rank = num;
			refDataList.Add(towerDefenseRankItemData);
		}
	}

	private TowerDefenseRankItemData CreateOwnSinglePassData(int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
		TowerDefenseRankItemData towerDefenseRankItemData = new TowerDefenseRankItemData(isOnline: false, value.IsDifficult, TowerDefencePassInfo.Create());
		SetSelfSinglePassData(towerDefenseRankItemData, instanceId);
		return towerDefenseRankItemData;
	}

	private TowerDefenseRankItemData CreateOwnMultiPassData(int instanceId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable towerDefenseInstanceByInstance = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId);
		TowerDefenceInstance value = towerDefenseInstanceByInstance.Value;
		TowerDefenseRankItemData towerDefenseRankItemData = new TowerDefenseRankItemData(isOnline: true, value.IsDifficult, TowerDefencePassInfo.Create());
		SetSelfMultiPassData(towerDefenseRankItemData, instanceId);
		return towerDefenseRankItemData;
	}

	private void RefreshOwnPassData(int instanceId)
	{
		if (!AllOwnSinglePassDataMap.TryGetValue(instanceId, out TowerDefenseRankItemData value))
		{
			value = CreateOwnSinglePassData(instanceId);
		}
		OwnSinglePassData = value;
		OwnSinglePassData.IsInRank = SinglePassDataList.Contains(value);
		if (!AllOwnMultiPassData.TryGetValue(instanceId, out TowerDefenseRankItemData value2))
		{
			value2 = CreateOwnMultiPassData(instanceId);
		}
		OwnMultiPassData = value2;
		OwnMultiPassData.IsInRank = MultiPassDataList.Contains(value2);
	}

	private List<TowerDefenseRankItemData> GetOrAddSinglePassData(int instanceId)
	{
		if (!AllSinglePassDataMap.TryGetValue(instanceId, out List<TowerDefenseRankItemData> value))
		{
			value = new List<TowerDefenseRankItemData>();
			AllSinglePassDataMap.Add(instanceId, value);
		}
		return value;
	}

	private List<TowerDefenseRankItemData> GetOrAddMultiPassData(int instanceId)
	{
		if (!AllMultiPassDataMap.TryGetValue(instanceId, out List<TowerDefenseRankItemData> value))
		{
			value = new List<TowerDefenseRankItemData>();
			AllMultiPassDataMap.Add(instanceId, value);
		}
		return value;
	}

	public void RefreshAllPassDataRank(int instanceId)
	{
		RefreshPassDataRank(instanceId, GetOrAddSinglePassData(instanceId), SinglePassDataList);
		RefreshPassDataRank(instanceId, GetOrAddMultiPassData(instanceId), MultiPassDataList);
		RefreshOwnPassData(instanceId);
		RefreshSelfRankItemDataName(instanceId);
	}

	public void SetFriendServerData(IReadOnlyList<OneTowerDefencePassInfo> friendPassDataList)
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		AllSinglePassDataMap.Clear();
		AllMultiPassDataMap.Clear();
		if (friendPassDataList.Count <= 0)
		{
			return;
		}
		foreach (OneTowerDefencePassInfo friendPassData in friendPassDataList)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(friendPassData.ChallengeId);
			bool isOnline = !friendPassData.IsSingle;
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			TowerDefenseRankItemData towerDefenseRankItemData = new TowerDefenseRankItemData(isOnline, value.IsDifficult, friendPassData.PassInfo);
			if (!towerDefenseRankItemData.IsSelfInData)
			{
				if (towerDefenseRankItemData.IsOnline)
				{
					value = towerDefenseConfigById.Value;
					GetOrAddMultiPassData(value.InstanceId).Add(towerDefenseRankItemData);
				}
				else
				{
					value = towerDefenseConfigById.Value;
					GetOrAddSinglePassData(value.InstanceId).Add(towerDefenseRankItemData);
				}
			}
		}
	}

	private void RemoveAllSelfPassData(Dictionary<int, List<TowerDefenseRankItemData>> dataMap)
	{
		foreach (KeyValuePair<int, List<TowerDefenseRankItemData>> item in dataMap)
		{
			List<TowerDefenseRankItemData> value = item.Value;
			for (int num = value.Count - 1; num >= 0; num--)
			{
				if (value[num].IsSelfInData)
				{
					value.RemoveAt(num);
				}
			}
		}
	}

	private void SetSelfSinglePassData(TowerDefenseRankItemData itemData, int instanceId)
	{
		itemData.IsSelf = true;
		AllOwnSinglePassDataMap[instanceId] = itemData;
	}

	private void SetSelfMultiPassData(TowerDefenseRankItemData itemData, int instanceId)
	{
		itemData.IsSelf = true;
		AllOwnMultiPassData[instanceId] = itemData;
	}

	public void SetSelfServerData(IReadOnlyList<OneTowerDefencePassInfo> selfPassDataList)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ca: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		RemoveAllSelfPassData(AllSinglePassDataMap);
		RemoveAllSelfPassData(AllMultiPassDataMap);
		if (selfPassDataList.Count <= 0)
		{
			return;
		}
		foreach (OneTowerDefencePassInfo selfPassData in selfPassDataList)
		{
			Nullable towerDefenseConfigById = InstanceDungeonConfig.Instance.GetTowerDefenseConfigById(selfPassData.ChallengeId);
			bool isOnline = !selfPassData.IsSingle;
			TowerDefenceInstance value = towerDefenseConfigById.Value;
			TowerDefenseRankItemData towerDefenseRankItemData = new TowerDefenseRankItemData(isOnline, value.IsDifficult, selfPassData.PassInfo);
			if (towerDefenseRankItemData.IsOnline)
			{
				value = towerDefenseConfigById.Value;
				SetSelfMultiPassData(towerDefenseRankItemData, value.InstanceId);
				value = towerDefenseConfigById.Value;
				GetOrAddMultiPassData(value.InstanceId)?.Add(towerDefenseRankItemData);
			}
			else
			{
				value = towerDefenseConfigById.Value;
				SetSelfSinglePassData(towerDefenseRankItemData, value.InstanceId);
				value = towerDefenseConfigById.Value;
				GetOrAddSinglePassData(value.InstanceId)?.Add(towerDefenseRankItemData);
			}
		}
	}

	public void RefreshSelfRankItemDataName(int instanceId)
	{
		if (AllSinglePassDataMap.TryGetValue(instanceId, out List<TowerDefenseRankItemData> value))
		{
			foreach (TowerDefenseRankItemData item in value)
			{
				if (item.IsSelfInData)
				{
					item.RefreshPlayerName(IsOpenAnonymousName);
				}
			}
		}
		if (!AllMultiPassDataMap.TryGetValue(instanceId, out List<TowerDefenseRankItemData> value2))
		{
			return;
		}
		foreach (TowerDefenseRankItemData item2 in value2)
		{
			if (item2.IsSelfInData)
			{
				item2.RefreshPlayerName(IsOpenAnonymousName);
			}
		}
	}

	public List<TowerDefenseRankItemData> GetRankDataListByTabType(TowerDefenceDefine.ETabType tabType)
	{
		if (tabType == TowerDefenceDefine.ETabType.Single)
		{
			return SinglePassDataList;
		}
		return MultiPassDataList;
	}

	public TowerDefenseRankItemData GetSelfRankDataByTabType(TowerDefenceDefine.ETabType tabType)
	{
		if (tabType == TowerDefenceDefine.ETabType.Single)
		{
			return OwnSinglePassData;
		}
		return OwnMultiPassData;
	}

	public string GetBestRecordText(int instanceId)
	{
		RefreshOwnPassData(instanceId);
		bool isEmpty = OwnSinglePassData.IsEmpty;
		bool isEmpty2 = OwnMultiPassData.IsEmpty;
		int passTime = OwnSinglePassData.PassTime;
		int passTime2 = OwnMultiPassData.PassTime;
		int num = 0;
		if (!isEmpty && !isEmpty2)
		{
			num = Math.Min(passTime, passTime2);
		}
		else if (!isEmpty)
		{
			num = passTime;
		}
		else if (!isEmpty2)
		{
			num = passTime2;
		}
		return TimeUtil.Instance.GetTimeDataFormat(num);
	}

	public bool HasOwnRecord(int instanceId)
	{
		RefreshOwnPassData(instanceId);
		if (OwnSinglePassData.IsEmpty)
		{
			return !OwnMultiPassData.IsEmpty;
		}
		return true;
	}

	public bool IsOwnSingleBestScore(int instanceId)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		bool isEmpty = OwnSinglePassData.IsEmpty;
		bool isEmpty2 = OwnMultiPassData.IsEmpty;
		if ((isEmpty == isEmpty2) & isEmpty)
		{
			return true;
		}
		if (isEmpty != isEmpty2)
		{
			return isEmpty2;
		}
		int passScore = OwnSinglePassData.PassScore;
		int passScore2 = OwnMultiPassData.PassScore;
		TowerDefenceInstance value = InstanceDungeonConfig.Instance.GetTowerDefenseInstanceByInstance(instanceId).Value;
		if (!value.IsDifficult)
		{
			return passScore >= passScore2;
		}
		return passScore <= passScore2;
	}

	public bool IsOwnSingleBestRecord(int instanceId)
	{
		bool isEmpty = OwnSinglePassData.IsEmpty;
		bool isEmpty2 = OwnMultiPassData.IsEmpty;
		if ((isEmpty == isEmpty2) & isEmpty)
		{
			return true;
		}
		if (isEmpty != isEmpty2)
		{
			return isEmpty2;
		}
		int passTime = OwnSinglePassData.PassTime;
		int passTime2 = OwnMultiPassData.PassTime;
		return passTime <= passTime2;
	}
}
