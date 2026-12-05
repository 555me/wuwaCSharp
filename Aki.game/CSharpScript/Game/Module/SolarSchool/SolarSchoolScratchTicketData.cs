using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolScratchTicketData
{
	public Nullable Config;

	private readonly SolarSchoolScratchTicketRewardPool RewardPool = new SolarSchoolScratchTicketRewardPool();

	private readonly List<SolarSchoolScratchTicketCellData> CellDataList = new List<SolarSchoolScratchTicketCellData>();

	private List<ScratchTicketRoundResult>? DiagonalResultList;

	private readonly List<int> RewardOrder = new List<int>();

	private int RevealedCount;

	private int Capacity;

	private int BoardSize;

	private int Counter;

	private int RevCounter;

	public bool IsFinish => RevealedCount >= Capacity;

	public bool Init(SolarSchoolScratchTicketCo config, IReadOnlyList<SolarSchoolScratchTicketRe>? rewards)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		Capacity = config.Size * config.Size;
		BoardSize = config.Size;
		if (Capacity <= 0)
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 刮卡边长非法", new ReadOnlySpan<(string, object)>(("size", (object)config.Size)));
			return false;
		}
		InitCellDataList();
		InitReward(rewards);
		return true;
	}

	private void InitCellDataList()
	{
		CellDataList.Clear();
		for (int i = 0; i < Capacity; i++)
		{
			CellDataList.Add(new SolarSchoolScratchTicketCellData(i));
		}
	}

	private void InitReward(IReadOnlyList<SolarSchoolScratchTicketRe>? rewards)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ce: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_0168: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0132: Unknown result type (might be due to invalid IL or missing references)
		if (rewards == null)
		{
			return;
		}
		for (int i = 0; i < rewards.Count; i++)
		{
			SolarSchoolScratchTicketRe val = rewards[i];
			if (val.RewardId > 0 && val.Weight > 0)
			{
				RewardPool.PutItem(new int[2] { i, val.Weight });
				if (!RewardOrder.Contains(val.RewardId))
				{
					RewardOrder.Add(val.RewardId);
				}
			}
		}
		for (int j = 0; j < Capacity; j++)
		{
			if (!RewardPool.HasItem())
			{
				break;
			}
			int[] item = RewardPool.GetItem();
			if (item == null)
			{
				break;
			}
			SolarSchoolScratchTicketRe val2 = rewards[item[0]];
			int rewardId = val2.RewardId;
			Nullable reward = SolarSchoolConfig.Instance.GetReward(rewardId);
			if (reward.HasValue)
			{
				SolarSchoolReward value = reward.Value;
				ESolarSchoolRewardType rewardType = (ESolarSchoolRewardType)value.RewardType;
				if (rewardType != ESolarSchoolRewardType.Item && rewardType != ESolarSchoolRewardType.PlayerAttr)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer = default;
					buffer[0] = ("rewardId", rewardId);
					ref(string, object) reference = ref buffer[1];
					value = reward.Value;
					reference = ("rewardType", value.RewardType);
					instance.Error((ELogModule)352, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 刮卡仅支持物品/属性奖励，跳过", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					GetCellDataByIndex(j)?.SetReward(reward.Value);
				}
			}
		}
	}

	public IReadOnlyList<SolarSchoolScratchTicketCellData> GetCellDataList()
	{
		return CellDataList;
	}

	public SolarSchoolScratchTicketCellData? GetCellDataByIndex(int index)
	{
		if (!CheckIndexValid(index))
		{
			return null;
		}
		return CellDataList[index];
	}

	public EScratchTicketRewardType DecideRevealType()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		EScratchTicketRewardType pityType = GetPityType();
		SolarSchoolScratchTicketCo value = Config.Value;
		int minCondition = value.MinCondition;
		value = Config.Value;
		int maxCondition = value.MaxCondition;
		value = Config.Value;
		int probability = value.Probability;
		if (Counter >= minCondition)
		{
			return HitPityType(pityType);
		}
		if (Random.Shared.Next(0, 100) >= probability)
		{
			return HitNormalType();
		}
		if (RevCounter >= maxCondition)
		{
			return HitNormalType();
		}
		return HitPityType(pityType);
	}

	private EScratchTicketRewardType GetPityType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolScratchTicketCo value = Config.Value;
		int type = value.Type;
		if (!Enum.IsDefined(typeof(EScratchTicketRewardType), type))
		{
			Log.Instance.Error((ELogModule)352, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 保底类型非法", new ReadOnlySpan<(string, object)>(("type", (object)type)));
			return EScratchTicketRewardType.Center;
		}
		return (EScratchTicketRewardType)type;
	}

	private EScratchTicketRewardType HitPityType(EScratchTicketRewardType pityType)
	{
		RevCounter++;
		Counter = 0;
		return pityType;
	}

	private EScratchTicketRewardType HitNormalType()
	{
		Counter++;
		RevCounter = 0;
		return EScratchTicketRewardType.Center;
	}

	public List<SolarSchoolReward> ApplyReveal(List<ScratchTicketRoundResult> results)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolReward> list = new List<SolarSchoolReward>();
		foreach (ScratchTicketRoundResult result in results)
		{
			foreach (ScratchTicketRewardResult reward in result.RewardList)
			{
				if (Unlock(reward.Index))
				{
					SolarSchoolScratchTicketCellData cellDataByIndex = GetCellDataByIndex(reward.Index);
					if (cellDataByIndex != null && cellDataByIndex.PlacedReward.HasValue)
					{
						list.Add(cellDataByIndex.PlacedReward.Value);
					}
				}
			}
		}
		return list;
	}

	private bool Unlock(int index)
	{
		SolarSchoolScratchTicketCellData cellDataByIndex = GetCellDataByIndex(index);
		if (cellDataByIndex == null || !cellDataByIndex.IsLock())
		{
			return false;
		}
		cellDataByIndex.Reveal();
		RevealedCount++;
		return true;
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
		list.Add(GetRoundResultData(new List<ScratchTicketRewardResult> { rewardResultData }, delayInterval, sequenceName));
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
			result.Add(GetRoundResultData(list, delayInterval));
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
			result.Add(GetRoundResultData(list, delayInterval));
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
		foreach (SolarSchoolScratchTicketCellData cellData in CellDataList)
		{
			if (!checkLock || cellData.IsLock())
			{
				list.Add(GetRewardResultData(cellData.Index, EScratchDirectionType.Center, checkLock: true));
			}
		}
		if (list.Count > 0)
		{
			int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
			result.Add(GetRoundResultData(list, delayInterval));
		}
	}

	private void PushRewardResultAlongDirection(List<ScratchTicketRoundResult> result, List<ScratchTicketRewardResult> rewardResultList, bool checkLock)
	{
		List<ScratchTicketRewardResult> list = new List<ScratchTicketRewardResult>(rewardResultList);
		int delayInterval = GetDelayInterval(isFirst: false, !checkLock);
		while (list.Count > 0)
		{
			result.Add(GetRoundResultData(list, delayInterval));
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
			SolarSchoolScratchTicketCellData cellDataByIndex = GetCellDataByIndex(num);
			if (cellDataByIndex != null && (!checkLock || cellDataByIndex.IsLock()))
			{
				roundResult.Add(GetRewardResultData(num, direction, checkLock));
				break;
			}
		}
		while (num >= 0);
	}

	private void PushRewardResult(List<ScratchTicketRewardResult> roundResult, int index, EScratchDirectionType direction, bool checkLock)
	{
		int cellDataIndexByDirection = GetCellDataIndexByDirection(index, direction);
		SolarSchoolScratchTicketCellData cellDataByIndex = GetCellDataByIndex(cellDataIndexByDirection);
		if (cellDataByIndex != null && (!checkLock || cellDataByIndex.IsLock()))
		{
			roundResult.Add(GetRewardResultData(cellDataIndexByDirection, direction, checkLock));
		}
	}

	private void PushSequenceRoundResult(List<ScratchTicketRoundResult> result, int delayInterval, string sequenceName)
	{
		result.Add(GetRoundResultData(new List<ScratchTicketRewardResult>(), delayInterval, sequenceName));
	}

	private bool CheckIndexValid(int index)
	{
		if (index >= 0)
		{
			return index < Capacity;
		}
		return false;
	}

	private ScratchTicketRoundResult GetRoundResultData(List<ScratchTicketRewardResult> rewardList, float delayInterval)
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
			SolarSchoolScratchTicketDefine.DirectionToSequenceMap.TryGetValue(directionType, out value);
		}
		return new ScratchTicketRewardResult
		{
			Index = index,
			DirectionType = directionType,
			SequenceType = value
		};
	}

	private int GetDelayInterval(bool isFirst, bool isWarning)
	{
		if (isFirst)
		{
			return 700;
		}
		if (isWarning)
		{
			return 50;
		}
		return 100;
	}

	private int GetCellDataIndex(int row, int column)
	{
		int boardSize = BoardSize;
		if (column < 0 || column >= boardSize || row < 0 || row >= boardSize)
		{
			return -1;
		}
		return row * boardSize + column;
	}

	private int GetCellDataIndexByDirection(int index, EScratchDirectionType directionType)
	{
		int boardSize = BoardSize;
		int num = index % boardSize;
		int num2 = index / boardSize;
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

	public List<SolarSchoolScratchTicketRewardShow> GetRemainRewardList()
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (SolarSchoolScratchTicketCellData cellData in CellDataList)
		{
			if (cellData.IsLock())
			{
				Nullable placedReward = cellData.PlacedReward;
				if (placedReward.HasValue)
				{
					SolarSchoolReward value = placedReward.Value;
					int id = value.Id;
					dictionary.TryGetValue(id, out var value2);
					int num = value2;
					value = placedReward.Value;
					dictionary[id] = num + value.Value;
				}
			}
		}
		List<SolarSchoolScratchTicketRewardShow> list = new List<SolarSchoolScratchTicketRewardShow>();
		foreach (int item in RewardOrder)
		{
			if (dictionary.TryGetValue(item, out var value3) && value3 > 0)
			{
				SolarSchoolScratchTicketRewardShow solarSchoolScratchTicketRewardShow = new SolarSchoolScratchTicketRewardShow();
				SolarSchoolScratchTicketRewardShow solarSchoolScratchTicketRewardShow2 = solarSchoolScratchTicketRewardShow;
				SolarSchoolScratchTicketRewardShow solarSchoolScratchTicketRewardShow3 = solarSchoolScratchTicketRewardShow;
				(ESolarSchoolRewardType, int, string) rewardData = GetRewardData(item);
				solarSchoolScratchTicketRewardShow.RewardType = rewardData.Item1;
				solarSchoolScratchTicketRewardShow2.TargetId = rewardData.Item2;
				solarSchoolScratchTicketRewardShow3.IconPath = rewardData.Item3;
				solarSchoolScratchTicketRewardShow.Count = value3;
				list.Add(solarSchoolScratchTicketRewardShow);
			}
		}
		return list;
	}

	public (ESolarSchoolRewardType RewardType, int TargetId, string IconPath) GetRewardData(int RewardId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		Nullable reward = SolarSchoolConfig.Instance.GetReward(RewardId);
		if (!reward.HasValue)
		{
			return (RewardType: ESolarSchoolRewardType.Item, TargetId: -1, IconPath: "");
		}
		SolarSchoolReward value = reward.Value;
		switch ((ESolarSchoolRewardType)value.RewardType)
		{
		case ESolarSchoolRewardType.PlayerAttr:
		{
			SolarSchoolConfig instance2 = SolarSchoolConfig.Instance;
			value = reward.Value;
			Nullable attr = instance2.GetAttr(value.TargetId);
			if (!attr.HasValue)
			{
				return (RewardType: ESolarSchoolRewardType.PlayerAttr, TargetId: -1, IconPath: "");
			}
			value = reward.Value;
			int targetId2 = value.TargetId;
			SolarSchoolAttr value3 = attr.Value;
			return (RewardType: ESolarSchoolRewardType.PlayerAttr, TargetId: targetId2, IconPath: value3.YellowIconSmall);
		}
		case ESolarSchoolRewardType.Item:
		{
			SolarSchoolConfig instance = SolarSchoolConfig.Instance;
			value = reward.Value;
			Nullable item = instance.GetItem(value.TargetId);
			if (!item.HasValue)
			{
				return (RewardType: ESolarSchoolRewardType.Item, TargetId: -1, IconPath: "");
			}
			value = reward.Value;
			int targetId = value.TargetId;
			SolarSchoolItem value2 = item.Value;
			return (RewardType: ESolarSchoolRewardType.Item, TargetId: targetId, IconPath: value2.Icon);
		}
		default:
			return (RewardType: ESolarSchoolRewardType.Item, TargetId: -1, IconPath: "");
		}
	}
}
