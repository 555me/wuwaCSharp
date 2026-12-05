using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;

[Model(0)]
public class MoonChasingRewardModel : ModelBase
{
	private readonly Dictionary<int, List<RewardTargetData>> DataTypeMap = new Dictionary<int, List<RewardTargetData>>();

	private readonly Dictionary<int, RewardTargetData> DataMap = new Dictionary<int, RewardTargetData>();

	public int TargetTotalCount;

	public int TargetGetCount;

	private static MoonChasingRewardModel? _Instance;

	public static MoonChasingRewardModel Instance => _Instance;

	private void AddDataType(RewardTargetData rewardTargetData)
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonTarget rewardTargetById = MoonChasingRewardConfig.Instance.GetRewardTargetById(rewardTargetData.Id);
		if (!DataTypeMap.TryGetValue(rewardTargetById.Type, out List<RewardTargetData> value))
		{
			value = new List<RewardTargetData>();
			DataTypeMap[rewardTargetById.Type] = value;
		}
		value.Add(rewardTargetData);
	}

	public void SetAllRewardTargetData(IEnumerable<TrackMoonTarget> dataList)
	{
		foreach (TrackMoonTarget data in dataList)
		{
			SetRewardTargetData(data);
		}
		EventSystem.Instance.Emit(EEventName.RefreshRewardTargetData);
	}

	public void SetRewardTargetData(TrackMoonTarget data)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (!DataMap.TryGetValue(data.Id, out RewardTargetData value))
		{
			value = new RewardTargetData(data.Id);
			AddDataType(value);
			ProcessTargetInfo(value);
			DataMap[data.Id] = value;
		}
		value.Current = data.Current;
		value.Target = data.Target;
		value.Status = data.Status;
	}

	private void ProcessTargetInfo(RewardTargetData data)
	{
		List<TItem> rewardList = data.GetRewardList();
		int tokenItemId = BusinessConfig.Instance.GetTokenItemId();
		foreach (TItem item in rewardList)
		{
			if (item.ItemData.ItemId == tokenItemId)
			{
				TargetTotalCount += item.Count;
			}
		}
	}

	public void TakenRewardTargetData(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (DataMap.TryGetValue(id, out RewardTargetData value))
		{
			value.Current = value.Target;
			value.Status = (TrackMoonTargetState)2;
			EventSystem.Instance.Emit(EEventName.TakenRewardTargetData, id);
		}
	}

	public TaskData GetTaskDataById(int id)
	{
		if (!DataMap.TryGetValue(id, out RewardTargetData value))
		{
			return null;
		}
		return value.ConvertToTaskData();
	}

	public List<TaskData> GetTaskDataByTabId(int tabId)
	{
		if (!DataTypeMap.TryGetValue(tabId, out List<RewardTargetData> value))
		{
			return new List<TaskData>();
		}
		List<TaskData> list = new List<TaskData>();
		foreach (RewardTargetData item in value)
		{
			list.Add(item.ConvertToTaskData());
		}
		return list;
	}

	public int SortTaskData(TaskData a, TaskData b)
	{
		if (a.Status == b.Status)
		{
			return a.TaskId - b.TaskId;
		}
		return a.Status - b.Status;
	}

	public bool GetTaskDataRedDotStateByTabId(int tabId)
	{
		foreach (TaskData item in GetTaskDataByTabId(tabId))
		{
			if (item.IsFinished)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetAllTaskDataRedDotState(bool withSpecialReward)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		foreach (TrackMoonTargetType rewardTargetTab in GetRewardTargetTabList())
		{
			TrackMoonTargetType current = rewardTargetTab;
			if (GetTaskDataRedDotStateByTabId(current.Id))
			{
				return true;
			}
		}
		if (withSpecialReward)
		{
			return GetSpecialTaskData()?.IsFinished ?? false;
		}
		return false;
	}

	public TaskData GetSpecialTaskData()
	{
		return GetTaskDataByTabId(5)[0];
	}

	public List<TrackMoonTargetType> GetRewardTargetTabList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<TrackMoonTargetType> allRewardTargetTypeList = MoonChasingRewardConfig.Instance.GetAllRewardTargetTypeList();
		List<TrackMoonTargetType> list = new List<TrackMoonTargetType>();
		foreach (TrackMoonTargetType item in allRewardTargetTypeList)
		{
			TrackMoonTargetType current = item;
			if (current.Id != 5)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public List<PayShopGoods> GetShopDataList()
	{
		return PayShopModel.Instance.GetPayShopTabData(PayShopDefine.EPayShopTabType.MoonChasing);
	}

	public int GetTokenItemCount()
	{
		int tokenItemId = BusinessConfig.Instance.GetTokenItemId();
		return InventoryModel.Instance.GetItemCountByConfigId(tokenItemId);
	}

	public bool GetShopRedDotState()
	{
		bool flag = true;
		foreach (PayShopGoods shopData in GetShopDataList())
		{
			if (flag && !shopData.IsSoldOut())
			{
				flag = false;
			}
			if (CheckShopItemCheckFlag(shopData))
			{
				return true;
			}
		}
		int value = ConfigCommonParamById.GetIntConfig("MoonChasingShopTipsValue").Value;
		if (value != 0 && !flag && GetTokenItemCount() >= value)
		{
			return true;
		}
		return false;
	}

	public bool CheckShopItemRedDotState(PayShopGoods shopData)
	{
		if (shopData.IsSoldOut() || shopData.IsLocked() || !shopData.IfCanBuy())
		{
			return false;
		}
		return !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.MoonChasingShopItemUnlock, shopData.GetGoodsId());
	}

	public bool ReadShopItemUnlockFlag(PayShopGoods shopData)
	{
		if (!CheckShopItemRedDotState(shopData))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.MoonChasingShopItemUnlock, shopData.GetGoodsId());
		SaveShopRedDot();
		return true;
	}

	public void SaveShopRedDot()
	{
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.MoonChasingShopItemUnlock);
		EventSystem.Instance.Emit(EEventName.MoonChasingRefreshRewardRedDot);
	}

	public bool CheckShopItemCheckFlag(PayShopGoods shopData)
	{
		if (shopData.IsSoldOut() || shopData.IsLocked() || !shopData.IfCanBuy())
		{
			return false;
		}
		return !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.MoonChasingShopItemChecked, shopData.GetGoodsId());
	}

	public bool ReadShopItemCheckFlag(List<PayShopGoods> shopDataList)
	{
		foreach (PayShopGoods shopData in shopDataList)
		{
			if (CheckShopItemCheckFlag(shopData))
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.MoonChasingShopItemChecked, shopData.GetGoodsId());
			}
		}
		NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.MoonChasingShopItemChecked);
		EventSystem.Instance.Emit(EEventName.MoonChasingRefreshRewardRedDot);
		return true;
	}

	public static MoonChasingRewardModel GetOrCreateInstance()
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
		_Instance = new MoonChasingRewardModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MoonChasingRewardModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
