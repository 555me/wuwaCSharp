using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class ScratchTicketData : ActivityBaseData
{
	private const int SCRATCH_TICKET_RED_DOT_CACHE_KEY = 100;

	private List<ScratchTicketRoundData> RoundDataList = new List<ScratchTicketRoundData>();

	private List<ScratchTicketConditionData> ConditionDataList = new List<ScratchTicketConditionData>();

	private Nullable Config;

	protected override void PhraseEx(ActivityData data)
	{
		ScratchCardActivityInfo scratchCardActivityInfo = data.ScratchCardActivityInfo;
		if (scratchCardActivityInfo != null)
		{
			InitData(scratchCardActivityInfo);
		}
	}

	public override bool NeedSelfControlFirstRedPoint()
	{
		return false;
	}

	public void InitData(ScratchCardActivityInfo activityInfo)
	{
		Config = ActivityScratchTicketConfig.Instance.GetScratchTicketConfig(Id);
		if (Config.HasValue)
		{
			InitRoundData((IEnumerable<ScratchCardRoundInfo>)activityInfo.RoundInfos);
			InitConditionData((IEnumerable<ScratchCardTimeInfo>)activityInfo.ScratchTimeInfos);
		}
	}

	private void InitRoundData(IEnumerable<ScratchCardRoundInfo> roundInfos)
	{
		if (RoundDataList.Count > 0)
		{
			return;
		}
		RoundDataList = new List<ScratchTicketRoundData>();
		foreach (ScratchCardRoundInfo roundInfo in roundInfos)
		{
			ScratchTicketRoundData scratchTicketRoundData = new ScratchTicketRoundData();
			scratchTicketRoundData.Init(roundInfo);
			RoundDataList.Add(scratchTicketRoundData);
		}
		RoundDataList.Sort((ScratchTicketRoundData a, ScratchTicketRoundData b) =>
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			ScratchCardRoundRe value = a.Config.Value;
			int preRoundId = value.PreRoundId;
			value = b.Config.Value;
			return preRoundId - value.PreRoundId;
		});
		UpdateAllRoundState();
	}

	public void UpdateAllRoundState()
	{
		for (int i = 0; i < RoundDataList.Count; i++)
		{
			ScratchTicketRoundData scratchTicketRoundData = RoundDataList[i];
			if (i == 0)
			{
				scratchTicketRoundData.UpdateRoundState(EScratchTicketRoundState.Finish);
				continue;
			}
			ScratchTicketRoundData scratchTicketRoundData2 = RoundDataList[i - 1];
			scratchTicketRoundData.UpdateRoundState(scratchTicketRoundData2.GetRoundState());
		}
	}

	public void UpdateCellReward(int roundId, ScratchCardRewardResponse message)
	{
		ScratchTicketRoundData roundDataById = GetRoundDataById(roundId);
		if (roundDataById != null)
		{
			roundDataById.UpdateCellDataReward((IEnumerable<KeyValuePair<int, ScratchCardRewardData>>)message.OpenIndex);
			roundDataById.UpdateRemainReward((IEnumerable<KeyValuePair<int, int>>)message.LeftRewardItem);
			UpdateAllRoundState();
		}
	}

	private void InitConditionData(IEnumerable<ScratchCardTimeInfo> conditionInfos)
	{
		if (ConditionDataList.Count > 0)
		{
			return;
		}
		ConditionDataList = new List<ScratchTicketConditionData>();
		foreach (ScratchCardTimeInfo conditionInfo in conditionInfos)
		{
			ScratchTicketConditionData scratchTicketConditionData = new ScratchTicketConditionData();
			scratchTicketConditionData.Init(conditionInfo);
			ConditionDataList.Add(scratchTicketConditionData);
		}
	}

	public void RefreshConditionData(List<ScratchCardTimeInfo> conditionInfos)
	{
		foreach (ScratchCardTimeInfo conditionInfo in conditionInfos)
		{
			GetConditionData(conditionInfo.Id)?.RefreshCondition(conditionInfo);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!ActivityHasClick())
		{
			return true;
		}
		int remainCount = GetRemainCount();
		if (HasRoundInProgress())
		{
			return remainCount > 0;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		return IsAllRoundFinish();
	}

	public bool IsInit()
	{
		return RoundDataList.Count > 0;
	}

	public bool ActivityHasClick()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 100, 0, 0) == 1;
	}

	public void ClickRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 100, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private ScratchTicketConditionData? GetConditionData(int id)
	{
		foreach (ScratchTicketConditionData conditionData in ConditionDataList)
		{
			if (conditionData.Id == id)
			{
				return conditionData;
			}
		}
		Log.Instance.Error((ELogModule)244, (ELogAuthor)59, "ScratchTicketData无法获取条件id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public Nullable GetScratchCardActivityConfig()
	{
		return Config;
	}

	public ScratchTicketRoundData? GetRoundDataById(int id)
	{
		foreach (ScratchTicketRoundData roundData in RoundDataList)
		{
			if (roundData.Id == id)
			{
				return roundData;
			}
		}
		return null;
	}

	public int GetFirstProgressRoundDataIndex()
	{
		int count = RoundDataList.Count;
		if (count <= 0)
		{
			return -1;
		}
		for (int i = 0; i < count; i++)
		{
			if (RoundDataList[i].GetRoundState() != EScratchTicketRoundState.Finish)
			{
				return i;
			}
		}
		return count - 1;
	}

	public int GetRoundDataIndex(ScratchTicketRoundData roundData)
	{
		for (int i = 0; i < RoundDataList.Count; i++)
		{
			if (RoundDataList[i] == roundData)
			{
				return i;
			}
		}
		return -1;
	}

	public ScratchTicketRoundData? GetFirstProgressRoundData()
	{
		int firstProgressRoundDataIndex = GetFirstProgressRoundDataIndex();
		if (firstProgressRoundDataIndex < 0)
		{
			return null;
		}
		return RoundDataList[firstProgressRoundDataIndex];
	}

	public List<ScratchTicketRoundData> GetRoundDataList()
	{
		return RoundDataList;
	}

	public List<ScratchTicketConditionData> GetConditionDataList()
	{
		return ConditionDataList;
	}

	public bool IsAllRoundFinish()
	{
		foreach (ScratchTicketRoundData roundData in RoundDataList)
		{
			if (roundData.GetRoundState() != EScratchTicketRoundState.Finish)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasRoundInProgress()
	{
		foreach (ScratchTicketRoundData roundData in RoundDataList)
		{
			if (roundData.GetRoundState() == EScratchTicketRoundState.InProgress)
			{
				return true;
			}
		}
		return false;
	}

	public int GetRemainCount()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardActivityRe value = Config.Value;
		int itemId = value.ItemId;
		return InventoryModel.Instance.GetCommonItemCount(itemId);
	}

	public int GetCostItemId()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		ScratchCardActivityRe value = Config.Value;
		return value.ItemId;
	}
}
