using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.ItemReward;

public class ScratchTicketRoundData
{
	public int Id;

	private long UnlockTime;

	public Nullable Config;

	private List<ScratchTicketCellData> CellDataList = new List<ScratchTicketCellData>();

	private int RewardCount;

	private List<TItem> RemainRewardList = new List<TItem>();

	private EScratchTicketRoundState RoundState;

	private readonly Dictionary<int, int> RewardSortMap = new Dictionary<int, int>();

	private int Capacity;

	private List<ScratchTicketRoundResult>? DiagonalResultList;

	public void Init(ScratchCardRoundInfo roundInfo)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Id = roundInfo.RoundId;
		Config = ActivityScratchTicketConfig.Instance.GetScratchTicketRoundConfig(Id);
		if (Config.HasValue)
		{
			ScratchCardRoundRe value = Config.Value;
			int size = value.Size;
			value = Config.Value;
			Capacity = size * value.Size;
			UnlockTime = roundInfo.UnlockTime;
			InitCellDataList();
			InitRewardSortMap();
			UpdateCellDataReward((IEnumerable<KeyValuePair<int, ScratchCardRewardData>>)roundInfo.RewardIds);
			UpdateRemainReward((IEnumerable<KeyValuePair<int, int>>)roundInfo.LeftRewardItem);
		}
	}

	private void InitCellDataList()
	{
		CellDataList.Clear();
		for (int i = 0; i < Capacity; i++)
		{
			ScratchTicketCellData item = new ScratchTicketCellData(i);
			CellDataList.Add(item);
		}
	}

	private void InitRewardSortMap()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		RewardSortMap.Clear();
		int num = 0;
		while (true)
		{
			int num2 = num;
			ScratchCardRoundRe value = Config.Value;
			if (num2 < value.RewardSortList().Length)
			{
				value = Config.Value;
				int key = value.RewardSortList()[num];
				RewardSortMap[key] = num;
				num++;
				continue;
			}
			break;
		}
	}

	public void UpdateCellDataReward(IEnumerable<KeyValuePair<int, ScratchCardRewardData>> rewardMap)
	{
		foreach (KeyValuePair<int, ScratchCardRewardData> item in rewardMap)
		{
			int key = item.Key;
			if (key >= 0 && key < CellDataList.Count)
			{
				CellDataList[key].SetRewardItem(item.Value);
				RewardCount++;
			}
		}
	}

	public void UpdateRemainReward(IEnumerable<KeyValuePair<int, int>> rewardList)
	{
		RemainRewardList.Clear();
		foreach (KeyValuePair<int, int> reward in rewardList)
		{
			int key = reward.Key;
			int value = reward.Value;
			TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value);
			RemainRewardList.Add(item);
		}
		RemainRewardList.Sort((TItem a, TItem b) =>
		{
			int num = (RewardSortMap.TryGetValue(a.ItemData.ItemId, out var value2) ? value2 : int.MaxValue);
			int num2 = (RewardSortMap.TryGetValue(b.ItemData.ItemId, out var value3) ? value3 : int.MaxValue);
			return num - num2;
		});
	}

	public void UpdateRoundState(EScratchTicketRoundState preState)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (TimeUtil.Instance.GetServerTimeStamp() <= (double)UnlockTime || preState != EScratchTicketRoundState.Finish)
		{
			RoundState = EScratchTicketRoundState.Lock;
			return;
		}
		int rewardCount = RewardCount;
		ScratchCardRoundRe value = Config.Value;
		int size = value.Size;
		value = Config.Value;
		if (rewardCount >= size * value.Size)
		{
			RoundState = EScratchTicketRoundState.Finish;
		}
		else
		{
			RoundState = EScratchTicketRoundState.InProgress;
		}
	}

	public long GetUnlockTime()
	{
		return UnlockTime;
	}

	public EScratchTicketRoundState GetPreRoundState()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		ActivityScratchTicketModel instance = ActivityScratchTicketModel.Instance;
		ScratchCardRoundRe value = Config.Value;
		return instance.GetScratchRoundData(value.PreRoundId)?.GetRoundState() ?? EScratchTicketRoundState.Finish;
	}

	public EScratchTicketRoundState GetRoundState()
	{
		return RoundState;
	}

	public List<ScratchTicketCellData> GetCellDataList()
	{
		return CellDataList;
	}

	public List<TItem> GetRemainRewardList()
	{
		return RemainRewardList;
	}

	public List<RewardItemData> GetRewardDataList(IEnumerable<KeyValuePair<int, int>> itemMap)
	{
		List<RewardItemData> list = new List<RewardItemData>();
		foreach (KeyValuePair<int, int> item2 in itemMap)
		{
			int key = item2.Key;
			int value = item2.Value;
			RewardItemData item = new RewardItemData(key, value);
			list.Add(item);
		}
		list.Sort((RewardItemData a, RewardItemData b) =>
		{
			int num = (RewardSortMap.TryGetValue(a.ConfigId, out var value2) ? value2 : int.MaxValue);
			int num2 = (RewardSortMap.TryGetValue(b.ConfigId, out var value3) ? value3 : int.MaxValue);
			return num - num2;
		});
		return list;
	}

	public List<ScratchTicketRoundResult> GetRewardResultList(int index, EScratchTicketRewardType rewardType)
	{
		if (!CheckIndexValid(index))
		{
			return new List<ScratchTicketRoundResult>();
		}
		return rewardType switch
		{
			EScratchTicketRewardType.Center => GetRewardCenterResult(index, 700f, "HamsterA"), 
			EScratchTicketRewardType.Cross => GetRewardCrossResult(index), 
			EScratchTicketRewardType.Row => GetRewardRowResult(index), 
			EScratchTicketRewardType.Column => GetRewardColumnResult(index), 
			EScratchTicketRewardType.ColumnAndRow => GetRewardRowAndColumnResult(index), 
			EScratchTicketRewardType.NineGridCell => GetRewardNineGridCellResult(index), 
			EScratchTicketRewardType.AllGrid => GetRemainingRewardResult(index), 
			_ => new List<ScratchTicketRoundResult>(), 
		};
	}

	private List<ScratchTicketRoundResult> GetRewardCenterResult(int index, float delayInterval, string sequenceName)
	{
		List<ScratchTicketRoundResult> list = new List<ScratchTicketRoundResult>();
		if (!CheckIndexValid(index))
		{
			return list;
		}
		ScratchTicketRewardResult rewardResultData = GetRewardResultData(index, EScratchDirectionType.Center, checkLock: true);
		ScratchTicketRoundResult roundResultData = GetRoundResultData(new List<ScratchTicketRewardResult> { rewardResultData }, delayInterval, sequenceName);
		list.Add(roundResultData);
		return list;
	}

	private List<ScratchTicketRoundResult> GetRewardCrossResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 700f, "HamsterB");
		PushRewardCrossRoundResult(rewardCenterResult, index, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardCrossRoundResult(rewardCenterResult, index, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardCrossRoundResult(List<ScratchTicketRoundResult> result, int index, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		PushRewardResult(list, index, EScratchDirectionType.Left, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Right, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Top, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Bottom, checkLock);
		if (list.Count > 0)
		{
			int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
			ScratchTicketRoundResult roundResultData = GetRoundResultData(list, delayInterval);
			result.Add(roundResultData);
		}
	}

	private List<ScratchTicketRoundResult> GetRewardNineGridCellResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 700f, "HamsterB");
		PushRewardNineGridCellRoundResult(rewardCenterResult, index, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardNineGridCellRoundResult(rewardCenterResult, index, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardNineGridCellRoundResult(List<ScratchTicketRoundResult> result, int index, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		PushRewardResult(list, index, EScratchDirectionType.Left, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Right, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Top, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.Bottom, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.LeftTop, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.LeftBottom, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.RightTop, checkLock);
		PushRewardResult(list, index, EScratchDirectionType.RightBottom, checkLock);
		if (list.Count > 0)
		{
			int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
			ScratchTicketRoundResult roundResultData = GetRoundResultData(list, delayInterval);
			result.Add(roundResultData);
		}
	}

	private List<ScratchTicketRoundResult> GetRewardRowResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 700f, "HamsterB");
		PushRewardRowRoundResult(rewardCenterResult, index, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardRowRoundResult(rewardCenterResult, index, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardRowRoundResult(List<ScratchTicketRoundResult> result, int index, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		PushDirectionFirstReward(list, index, EScratchDirectionType.Left, checkLock);
		PushDirectionFirstReward(list, index, EScratchDirectionType.Right, checkLock);
		PushRewardResultAlongDirection(result, list, checkLock);
	}

	private List<ScratchTicketRoundResult> GetRewardColumnResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 700f, "HamsterB");
		PushRewardColumnRoundResult(rewardCenterResult, index, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardColumnRoundResult(rewardCenterResult, index, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardColumnRoundResult(List<ScratchTicketRoundResult> result, int index, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		PushDirectionFirstReward(list, index, EScratchDirectionType.Top, checkLock);
		PushDirectionFirstReward(list, index, EScratchDirectionType.Bottom, checkLock);
		PushRewardResultAlongDirection(result, list, checkLock);
	}

	private List<ScratchTicketRoundResult> GetRewardRowAndColumnResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 700f, "HamsterB");
		PushRewardRowAndColumnRoundResult(rewardCenterResult, index, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardRowAndColumnRoundResult(rewardCenterResult, index, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardRowAndColumnRoundResult(List<ScratchTicketRoundResult> result, int index, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		PushDirectionFirstReward(list, index, EScratchDirectionType.Top, checkLock);
		PushDirectionFirstReward(list, index, EScratchDirectionType.Bottom, checkLock);
		PushDirectionFirstReward(list, index, EScratchDirectionType.Left, checkLock);
		PushDirectionFirstReward(list, index, EScratchDirectionType.Right, checkLock);
		PushRewardResultAlongDirection(result, list, checkLock);
	}

	private List<ScratchTicketRoundResult> GetRemainingRewardResult(int index)
	{
		List<ScratchTicketRoundResult> rewardCenterResult = GetRewardCenterResult(index, 1000f, "HamsterC");
		PushRewardRemainingRoundResult(rewardCenterResult, checkLock: false);
		PushSequenceRoundResult(rewardCenterResult, 250, "InnerGlow");
		PushRewardRemainingRoundResult(rewardCenterResult, checkLock: true);
		return rewardCenterResult;
	}

	private void PushRewardRemainingRoundResult(List<ScratchTicketRoundResult> result, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		foreach (ScratchTicketCellData cellData in GetCellDataList())
		{
			if (!checkLock || cellData.IsLock())
			{
				ScratchTicketRewardResult rewardResultData = GetRewardResultData(cellData.Index, EScratchDirectionType.Center, checkLock: true);
				list.Add(rewardResultData);
			}
		}
		if (list.Count > 0)
		{
			int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
			ScratchTicketRoundResult roundResultData = GetRoundResultData(list, delayInterval);
			result.Add(roundResultData);
		}
	}

	private void PushRewardResultAlongDirection(List<ScratchTicketRoundResult> result, List<ScratchTicketRewardResult> rewardResultList, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>(rewardResultList);
		int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
		while (list.Count > 0)
		{
			ScratchTicketRoundResult roundResultData = GetRoundResultData(list, delayInterval);
			result.Add(roundResultData);
			List<ScratchTicketRewardResult> list2 = new List<ScratchTicketRewardResult>();
			foreach (ScratchTicketRewardResult item in list)
			{
				PushDirectionFirstReward(list2, item.Index, item.DirectionType, checkLock);
			}
			list = list2;
		}
	}

	private void PushDirectionFirstReward(List<ScratchTicketRewardResult> roundResult, int index, EScratchDirectionType direction, bool checkLock)
	{
		int num = index;
		do
		{
			num = GetCellDataIndexByDirection(num, direction);
			ScratchTicketCellData cellDataByIndex = GetCellDataByIndex(num);
			if (cellDataByIndex != null && (!checkLock || cellDataByIndex.IsLock()))
			{
				ScratchTicketRewardResult rewardResultData = GetRewardResultData(num, direction, checkLock);
				roundResult.Add(rewardResultData);
				break;
			}
		}
		while (num >= 0);
	}

	private void PushRewardResult(List<ScratchTicketRewardResult> roundResult, int index, EScratchDirectionType direction, bool checkLock)
	{
		int cellDataIndexByDirection = GetCellDataIndexByDirection(index, direction);
		ScratchTicketCellData cellDataByIndex = GetCellDataByIndex(cellDataIndexByDirection);
		if (cellDataByIndex != null && (!checkLock || cellDataByIndex.IsLock()))
		{
			ScratchTicketRewardResult rewardResultData = GetRewardResultData(cellDataIndexByDirection, direction, checkLock);
			roundResult.Add(rewardResultData);
		}
	}

	private void PushSequenceRoundResult(List<ScratchTicketRoundResult> result, int delayInterval, string sequenceName)
	{
		ScratchTicketRoundResult roundResultData = GetRoundResultData(new List<ScratchTicketRewardResult>(), delayInterval, sequenceName);
		result.Add(roundResultData);
	}

	public List<ScratchTicketRoundResult> GetDiagonalResultList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (DiagonalResultList != null)
		{
			return DiagonalResultList;
		}
		DiagonalResultList = new List<ScratchTicketRoundResult>();
		ScratchCardRoundRe value = Config.Value;
		int size = value.Size;
		for (int i = 0; i < size * 2; i++)
		{
			PushDiagonalRoundResult(DiagonalResultList, i);
		}
		return DiagonalResultList;
	}

	private void PushDiagonalRoundResult(List<ScratchTicketRoundResult> result, int roundIndex)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>();
		for (int i = 0; i <= roundIndex; i++)
		{
			int column = roundIndex - i;
			int cellDataIndex = GetCellDataIndex(i, column);
			if (cellDataIndex >= 0)
			{
				ScratchTicketRewardResult item = new ScratchTicketRewardResult
				{
					Index = cellDataIndex,
					DirectionType = EScratchDirectionType.Center,
					SequenceType = ECellSequenceType.Reveal
				};
				list.Add(item);
			}
		}
		ScratchTicketRoundResult roundResultData = GetRoundResultData(list, 30);
		result.Add(roundResultData);
	}

	private bool CheckIndexValid(int index, bool needLog = true)
	{
		if (index >= 0)
		{
			return index < Capacity;
		}
		return false;
	}

	private ScratchTicketRoundResult GetRoundResultData(List<ScratchTicketRewardResult> rewardList, int delayInterval)
	{
		return GetRoundResultData(rewardList, delayInterval, "Empty");
	}

	private ScratchTicketRoundResult GetRoundResultData(List<ScratchTicketRewardResult> rewardList, float delayInterval, string sequenceName)
	{
		return new ScratchTicketRoundResult
		{
			RewardList = rewardList,
			DelayInterval = delayInterval,
			SequenceName = sequenceName
		};
	}

	private ScratchTicketRewardResult GetRewardResultData(int index, EScratchDirectionType directionType, bool checkLock)
	{
		ECellSequenceType value = ECellSequenceType.Warning;
		if (checkLock)
		{
			ActivityScratchTicketDefine.DirectionToSequenceMap.TryGetValue(directionType, out value);
		}
		return new ScratchTicketRewardResult
		{
			Index = index,
			DirectionType = directionType,
			SequenceType = value
		};
	}

	private int GetDelayInterval(bool isFirst, bool isWaring)
	{
		if (isFirst)
		{
			return 700;
		}
		if (isWaring)
		{
			return 50;
		}
		return 100;
	}

	public ScratchTicketCellData GetCellDataByIndex(int index)
	{
		if (!CheckIndexValid(index))
		{
			return null;
		}
		return CellDataList[index];
	}

	private int GetCellDataIndex(int row, int column)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardRoundRe value = Config.Value;
		int size = value.Size;
		if (column < 0 || column >= size || row < 0 || row >= size)
		{
			return -1;
		}
		return row * size + column;
	}

	private int GetCellDataIndexByDirection(int index, EScratchDirectionType directionType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardRoundRe value = Config.Value;
		int size = value.Size;
		int num = index % size;
		int num2 = index / size;
		switch (directionType)
		{
		case EScratchDirectionType.Top:
			num2--;
			break;
		case EScratchDirectionType.Bottom:
			num2++;
			break;
		case EScratchDirectionType.Left:
			num--;
			break;
		case EScratchDirectionType.Right:
			num++;
			break;
		case EScratchDirectionType.LeftTop:
			num2--;
			num--;
			break;
		case EScratchDirectionType.LeftBottom:
			num2++;
			num--;
			break;
		case EScratchDirectionType.RightTop:
			num2--;
			num++;
			break;
		case EScratchDirectionType.RightBottom:
			num2++;
			num++;
			break;
		}
		return GetCellDataIndex(num2, num);
	}
}
