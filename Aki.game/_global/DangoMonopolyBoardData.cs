using System;
using System.Collections.Generic;
using System.Diagnostics;
using Aki.Config;
using CSharpScript.Game.Module.ItemReward;

public class DangoMonopolyBoardData
{
	public int Id;

	public int GroupId;

	public int Index;

	public bool IsRewarded;

	public int RewardItemId;

	public int RewardItemCount;

	public string FinishTitle = "";

	public string FinishDesc = "";

	public readonly List<DangoMonopolyGridData> GridList = new List<DangoMonopolyGridData>();

	public readonly Dictionary<int, DangoMonopolyGridData> GridMap = new Dictionary<int, DangoMonopolyGridData>();

	public ActivityDangoMonopolyData? ActivityData;

	public long UnlockTime;

	public int RecordRollDiceTimes;

	public readonly Dictionary<int, int> RecordTriggerBuffMap = new Dictionary<int, int>();

	public readonly List<int> OwnedBuffIdList = new List<int>();

	public static DangoMonopolyBoardData Create(DangoMonopolyBoard config, int index)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		DangoMonopolyBoardData dangoMonopolyBoardData = new DangoMonopolyBoardData(config.BoardId, index);
		dangoMonopolyBoardData.Init(config);
		return dangoMonopolyBoardData;
	}

	private DangoMonopolyBoardData(int id, int index)
	{
		Id = id;
		Index = index;
	}

	private void Init(DangoMonopolyBoard config)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		RewardItemId = config.ItemId;
		RewardItemCount = config.ItemNum;
		GroupId = config.BoardGroupId;
		FinishTitle = config.FinishTitle;
		FinishDesc = config.FinishDesc;
		DangoMonopolyGrid[] gridList = ActivityDangoMonopolyConfig.Instance.GetGridList(config.GridGroupId);
		for (int i = 0; i < gridList.Length; i++)
		{
			DangoMonopolyGrid config2 = gridList[i];
			DangoMonopolyGridData dangoMonopolyGridData = DangoMonopolyGridData.Create(config2, i, this);
			GridList.Add(dangoMonopolyGridData);
			GridMap.Add(config2.GridId, dangoMonopolyGridData);
		}
	}

	public void SetActivityData(ActivityDangoMonopolyData data)
	{
		ActivityData = data;
	}

	public void SetRewarded(bool isRewarded)
	{
		IsRewarded = isRewarded;
	}

	public bool IsFinish()
	{
		DangoMonopolyBoardData dangoMonopolyBoardData = ActivityData?.CurrentBoardData;
		if (dangoMonopolyBoardData != null && dangoMonopolyBoardData.IsGreaterIndex(Index))
		{
			return true;
		}
		if (dangoMonopolyBoardData != null && dangoMonopolyBoardData.IsEqualIndex(Index))
		{
			DangoMonopolyGridData currentGridData = GetCurrentGridData();
			if (currentGridData == null || !currentGridData.IsLessIndex(GridList.Count - 1))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsRunning()
	{
		return (ActivityData?.CurrentBoardData)?.IsEqualIndex(Index) ?? false;
	}

	public DangoMonopolyGridData? GetCurrentGridData()
	{
		if (IsRunning())
		{
			return ActivityData?.RunningGridData;
		}
		return null;
	}

	public bool IsGreaterIndex(int index)
	{
		return Index > index;
	}

	public bool IsEqualIndex(int index)
	{
		return Index == index;
	}

	public bool IsLessIndex(int index)
	{
		return Index < index;
	}

	public bool IsCanReceiveReward()
	{
		if (IsRewarded)
		{
			return false;
		}
		if (!IsFinish())
		{
			return false;
		}
		return true;
	}

	public List<IDangoMonopolyRoundBuffData> GetDangoBuffShowList()
	{
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		List<IDangoMonopolyRoundBuffData> list = new List<IDangoMonopolyRoundBuffData>();
		int finishGridNum = GetFinishGridNum();
		foreach (DangoMonopolyGridData grid in GridList)
		{
			DangoData dangoData = grid.GetDangoData();
			if (dangoData != null)
			{
				int id = dangoData.Id;
				Nullable addPropertyConfig = grid.GetAddPropertyConfig();
				DangoMonopolyRoundBuffData dangoMonopolyRoundBuffData = new DangoMonopolyRoundBuffData
				{
					DangoId = id
				};
				int propertyId;
				DangoMonopolyProperty valueOrDefault;
				if (!addPropertyConfig.HasValue)
				{
					propertyId = 0;
				}
				else
				{
					valueOrDefault = addPropertyConfig.GetValueOrDefault();
					propertyId = valueOrDefault.Id;
				}
				dangoMonopolyRoundBuffData.PropertyId = propertyId;
				dangoMonopolyRoundBuffData.GridId = grid.Id;
				dangoMonopolyRoundBuffData.IsActive = finishGridNum >= grid.GetPosition();
				dangoMonopolyRoundBuffData.DangoIcon = dangoData.Icon;
				dangoMonopolyRoundBuffData.DangoName = dangoData.NameKey;
				object obj;
				if (!addPropertyConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					valueOrDefault = addPropertyConfig.GetValueOrDefault();
					obj = valueOrDefault.Desc;
				}
				if (obj == null)
				{
					obj = $"not property, gridId: {grid.Id}";
				}
				dangoMonopolyRoundBuffData.PropertyDesc = (string)obj;
				object obj2;
				if (!addPropertyConfig.HasValue)
				{
					obj2 = null;
				}
				else
				{
					valueOrDefault = addPropertyConfig.GetValueOrDefault();
					obj2 = valueOrDefault.Title;
				}
				if (obj2 == null)
				{
					obj2 = $"not property, gridId: {grid.Id}";
				}
				dangoMonopolyRoundBuffData.PropertyTitle = (string)obj2;
				DangoMonopolyRoundBuffData item = dangoMonopolyRoundBuffData;
				list.Add(item);
			}
		}
		return list;
	}

	public List<RewardItemData> GetAllGridRewardItemList()
	{
		List<IDangoMonopolyItemShowData> list = new List<IDangoMonopolyItemShowData>();
		foreach (DangoMonopolyGridData grid in GridList)
		{
			if (grid.IsExistItem())
			{
				DangoMonopolyItemShowData item = new DangoMonopolyItemShowData
				{
					Id = grid.ItemId,
					Num = grid.ItemCount,
					IsDouble = grid.IsActiveDouble(),
					UniqueId = 0
				};
				list.Add(item);
			}
		}
		return ActivityData?.GetItemShowList(list) ?? new List<RewardItemData>();
	}

	public int GetPosition()
	{
		return Index + 1;
	}

	public int GetFinishGridNum()
	{
		if (IsFinish())
		{
			return GridList.Count;
		}
		return GetCurrentGridData()?.GetPosition() ?? 0;
	}

	public int InitStartMoveDango(int step)
	{
		if (!IsRunning())
		{
			return 0;
		}
		DangoMonopolyGridData currentGridData = GetCurrentGridData();
		if (currentGridData == null)
		{
			DangoMonopolyGridData dangoMonopolyGridData = ((step < GridList.Count) ? GridList[step] : GridList[GridList.Count - 1]);
			ActivityData?.UpdateTargetGrid(dangoMonopolyGridData?.Id ?? 0);
			return dangoMonopolyGridData?.GetPosition() ?? 0;
		}
		int index = currentGridData.Index;
		int num = Math.Min(index + step, GridList.Count - 1);
		int result = num - index;
		DangoMonopolyGridData dangoMonopolyGridData2 = GridList[num];
		ActivityDangoMonopolyData? activityData = ActivityData;
		if (activityData != null)
		{
			activityData.UpdateTargetGrid(dangoMonopolyGridData2.Id);
			return result;
		}
		return result;
	}

	public bool MoveDangoOneStep()
	{
		if (!IsRunning())
		{
			return false;
		}
		int valueOrDefault = (ActivityData?.RunningGridData?.Id).GetValueOrDefault();
		int valueOrDefault2 = (ActivityData?.TargetGridData?.Id).GetValueOrDefault();
		int id = Math.Min(valueOrDefault + 1, valueOrDefault2);
		ActivityData?.UpdateRunningGrid(id);
		return true;
	}

	public bool IsMoveToTarget()
	{
		int valueOrDefault = (ActivityData?.RunningGridData?.Id).GetValueOrDefault();
		int valueOrDefault2 = (ActivityData?.TargetGridData?.Id).GetValueOrDefault();
		return valueOrDefault == valueOrDefault2;
	}

	public int GetEndGridId()
	{
		if (GridList.Count <= 0)
		{
			return 0;
		}
		return GridList[GridList.Count - 1].Id;
	}

	public int GetStartGridId()
	{
		if (GridList.Count <= 0)
		{
			return 0;
		}
		return GridList[0].Id;
	}

	public DangoMonopolyGridData? GetFirstDoubleGrid()
	{
		foreach (DangoMonopolyGridData grid in GridList)
		{
			if (grid.PropertyIsDouble())
			{
				return grid;
			}
		}
		return null;
	}

	public bool IsLock()
	{
		return GetUnlockRemainTime() > 0.0;
	}

	public double GetUnlockRemainTime()
	{
		if (UnlockTime <= 0)
		{
			return 0.0;
		}
		return Math.Max(0.0, (double)UnlockTime - TimeUtil.Instance.GetServerTime());
	}

	public void UpdateUnlockTime(long time)
	{
		UnlockTime = time;
	}

	public void UpdateRollDiceTimes(int num)
	{
		RecordRollDiceTimes = num;
	}

	public void AddRollDiceTimes()
	{
		RecordRollDiceTimes++;
	}

	public void UpdateRecordTriggerBuff(int id, int times)
	{
		RecordTriggerBuffMap[id] = times;
	}

	public void AddRecordTriggerBuff(int id)
	{
		if (id > 0)
		{
			if (!RecordTriggerBuffMap.TryGetValue(id, out var value))
			{
				value = 0;
			}
			RecordTriggerBuffMap[id] = value + 1;
		}
	}

	public void ClearRecordTriggerBuff()
	{
		RecordTriggerBuffMap.Clear();
	}

	public int GetRecordTriggerBuffTotalTimes()
	{
		int num = 0;
		foreach (KeyValuePair<int, int> item in RecordTriggerBuffMap)
		{
			ActivityDangoMonopolyData? activityData = ActivityData;
			if (activityData == null || !activityData.BuffIsImplicit(item.Key))
			{
				num += item.Value;
			}
		}
		return num;
	}

	public void UpdateOwnedBuffIdList(int id)
	{
		OwnedBuffIdList.Add(id);
	}

	public void ClearOwnedBuffIdList()
	{
		OwnedBuffIdList.Clear();
	}

	public List<DangoMonopolyGridData> GetGridListDango()
	{
		List<DangoMonopolyGridData> list = new List<DangoMonopolyGridData>();
		foreach (DangoMonopolyGridData grid in GridList)
		{
			if (grid.IsExistDango())
			{
				list.Add(grid);
			}
		}
		return list;
	}

	public int GetDangoIdByBuffId(int buffId)
	{
		foreach (DangoMonopolyGridData item in GetGridListDango())
		{
			if (item.AddPropertyId == buffId)
			{
				return item.DangoId;
			}
		}
		return (ActivityData?.Dango?.Id).GetValueOrDefault();
	}

	[Conditional("DEBUG")]
	public void LogInfo()
	{
	}
}
