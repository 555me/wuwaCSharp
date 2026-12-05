using System;
using System.Collections.Generic;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ItemReward;

[Model(0)]
public class ActivityScratchTicketModel : ModelBase
{
	private ScratchTicketData? ScratchTicketData;

	private static ActivityScratchTicketModel? _Instance;

	public static ActivityScratchTicketModel Instance => _Instance;

	public ScratchTicketData? GetScratchTicketData()
	{
		return ScratchTicketData;
	}

	public void SetScratchTicketData(ScratchTicketData data)
	{
		ScratchTicketData = data;
	}

	public ScratchTicketRoundData? GetScratchRoundData(int roundId)
	{
		if (ScratchTicketData == null)
		{
			return null;
		}
		return ScratchTicketData.GetRoundDataById(roundId);
	}

	public void OnScratchCardCountInfoNotify(ScratchCardCountInfoNotify message)
	{
		if (ScratchTicketData != null)
		{
			ScratchTicketData.UpdateAllRoundState();
			ScratchTicketData.RefreshConditionData(new List<ScratchCardTimeInfo>((IEnumerable<ScratchCardTimeInfo>)message.ScratchTimeInfos));
			EventSystem.Instance.Emit(EEventName.OnScratchTicketConditionRefresh);
		}
	}

	public void OnScratchCardRewardResponse(int index, int roundId, ScratchCardRewardResponse message, Action<EScratchTicketRewardType, int, List<ScratchTicketRoundResult>, List<RewardItemData>> callback)
	{
		if (ScratchTicketData != null)
		{
			ScratchTicketRoundData roundDataById = ScratchTicketData.GetRoundDataById(roundId);
			if (roundDataById != null)
			{
				List<ScratchTicketRoundResult> rewardResultList = roundDataById.GetRewardResultList(index, (EScratchTicketRewardType)message.OpenType);
				ScratchTicketData.UpdateCellReward(roundId, message);
				List<RewardItemData> rewardDataList = roundDataById.GetRewardDataList((IEnumerable<KeyValuePair<int, int>>)message.ItemMap);
				callback((EScratchTicketRewardType)message.OpenType, roundId, rewardResultList, rewardDataList);
				EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ScratchTicketData.Id);
			}
		}
	}

	public static ActivityScratchTicketModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityScratchTicketModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityScratchTicketModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
