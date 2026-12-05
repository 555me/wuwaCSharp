using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Plot.Flow;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.MingSu;

[Model(0)]
public class MingSuModel : ModelBase
{
	private readonly Dictionary<int, MingSuInstance> DragonPoolInstanceMap = new Dictionary<int, MingSuInstance>();

	private readonly HashSet<int> IsDragonPoolCompositeRewardIdSet = new HashSet<int>();

	private ConfirmBoxDataNew? UpData;

	private int CurrentDragonPoolId;

	public object? UpgradeFlow;

	public int CurrentPreviewLevel;

	private int CollectItemConfigId;

	public long? CurrentInteractCreatureDataLongId;

	private readonly HashSet<int> MingSuItemIdSet = new HashSet<int>();

	private int LastLevel;

	private static MingSuModel? _Instance;

	public int MingSuLastLevel
	{
		get
		{
			return LastLevel;
		}
		set
		{
			LastLevel = value;
		}
	}

	public static MingSuModel Instance => _Instance;

	protected override bool OnInit()
	{
		InitData();
		EventSystem.Instance.Add<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		return true;
	}

	protected override bool OnClear()
	{
		EventSystem.Instance.Remove<int, int>(EEventName.OnCommonItemCountAnyChange, OnCommonItemCountAnyChange);
		return true;
	}

	public void InitData()
	{
		InitMingSuMap();
		InitDragonPoolCompositeRewardIdSet();
		InitMingSuItemIdSet();
	}

	public bool IsIdInDragonPoolCompositeRewardIdSet(int id)
	{
		return IsDragonPoolCompositeRewardIdSet.Contains(id);
	}

	public void SetCurrentDragonPoolId(int dragonPoolId)
	{
		CurrentDragonPoolId = dragonPoolId;
	}

	public int GetCurrentDragonPoolId()
	{
		return CurrentDragonPoolId;
	}

	public void SetCollectItemConfigId(int itemConfigId)
	{
		CollectItemConfigId = itemConfigId;
	}

	public int GetCollectItemConfigId()
	{
		return CollectItemConfigId;
	}

	public void RefreshDragonPoolActiveStatus(int dragonPoolId, int finishedLevel)
	{
		if (DragonPoolInstanceMap.TryGetValue(dragonPoolId, out MingSuInstance value))
		{
			value.SetDragonPoolState(finishedLevel);
		}
	}

	public void RefreshDragonPoolDropItems(DragonPoolConf dragonPoolConf)
	{
		if (DragonPoolInstanceMap.TryGetValue(dragonPoolConf.DragonPoolId, out MingSuInstance value))
		{
			RepeatedField<ItemDict> dropItems = dragonPoolConf.DropItems;
			ItemDict[] array = new ItemDict[dropItems.Count];
			for (int i = 0; i < dropItems.Count; i++)
			{
				array[i] = dropItems[i];
			}
			value.SetDropItemList(array);
		}
	}

	public void RefreshDarkCoastGuardInfo(int dragonPoolId, int[] guardIds, int[] receivedList)
	{
		if (GetDragonPoolInstanceById(dragonPoolId) is DarkCoastDeliveryData darkCoastDeliveryData)
		{
			darkCoastDeliveryData.RefreshLevelDataState(guardIds, receivedList);
		}
	}

	public void RefreshDragonPoolLevel(int dragonPoolId, int level)
	{
		if (DragonPoolInstanceMap.TryGetValue(dragonPoolId, out MingSuInstance value))
		{
			value.SetDragonPoolLevel(level);
		}
	}

	public void RefreshDragonPoolHadCoreCount(int dragonPoolId, int coreCount)
	{
		if (DragonPoolInstanceMap.TryGetValue(dragonPoolId, out MingSuInstance value))
		{
			value.SetHadCoreCount(coreCount);
		}
	}

	public void RefreshDragonPoolLevelGains(int dragonPoolId, int levelGain)
	{
		if (DragonPoolInstanceMap.TryGetValue(dragonPoolId, out MingSuInstance value))
		{
			value.SetLevelGainList(levelGain);
		}
	}

	public void UpdateDragonPoolInfoMap(RepeatedField<DragonPoolInfo> dragonPoolInfoList)
	{
		for (int i = 0; i < dragonPoolInfoList.Count; i++)
		{
			DoUpdateDragonPoolInfoMap(dragonPoolInfoList[i]);
		}
	}

	public void DoUpdateDragonPoolInfoMap(DragonPoolInfo dragonPoolInfo)
	{
		RefreshDragonPoolActiveStatus(dragonPoolInfo.DragonPoolId, dragonPoolInfo.LevelGains);
		RefreshDragonPoolLevel(dragonPoolInfo.DragonPoolId, dragonPoolInfo.Level);
		RefreshDragonPoolHadCoreCount(dragonPoolInfo.DragonPoolId, dragonPoolInfo.InjectedCoreItemCount);
	}

	private void InitMingSuMap()
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DragonPool> configList = ConfigDragonPoolAll.GetConfigList(true);
		if (configList != null)
		{
			for (int i = 0; i < configList.Count; i++)
			{
				DragonPool val = configList[i];
				MingSuInstance mingSuInstanceById = GetMingSuInstanceById(val.Id);
				DragonPoolInstanceMap[val.Id] = mingSuInstanceById;
			}
		}
	}

	private void InitDragonPoolCompositeRewardIdSet()
	{
		List<int> isDragonPoolCompositeRewardIdList = CollectItemConfig.Instance.GetIsDragonPoolCompositeRewardIdList();
		if (isDragonPoolCompositeRewardIdList != null)
		{
			for (int i = 0; i < isDragonPoolCompositeRewardIdList.Count; i++)
			{
				IsDragonPoolCompositeRewardIdSet.Add(isDragonPoolCompositeRewardIdList[i]);
			}
		}
	}

	private void InitMingSuItemIdSet()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DragonPool> allDragonPoolConfigList = CollectItemConfig.Instance.GetAllDragonPoolConfigList();
		if (allDragonPoolConfigList != null)
		{
			for (int i = 0; i < allDragonPoolConfigList.Count; i++)
			{
				DragonPool val = allDragonPoolConfigList[i];
				MingSuItemIdSet.Add(val.CoreId);
			}
		}
	}

	private MingSuInstance GetMingSuInstanceById(int id)
	{
		if (id == 3)
		{
			return new DarkCoastDeliveryData(id);
		}
		return new MingSuInstance(id);
	}

	public MingSuInstance? GetDragonPoolInstanceById(int dragonPoolId)
	{
		DragonPoolInstanceMap.TryGetValue(dragonPoolId, out MingSuInstance value);
		return value;
	}

	public int GetTargetDragonPoolLevelById(int dragonPoolId)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetDragonPoolLevel() ?? 0;
	}

	public int GetTargetDragonPoolMaxLevelById(int dragonPoolId)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetDragonPoolMaxLevel() ?? 0;
	}

	public int GetTargetDragonPoolCoreCountById(int dragonPoolId)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetHadCoreCount() ?? 0;
	}

	public int GetTargetDragonPoolLevelNeedCoreById(int dragonPoolId, int level)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetNeedCoreCount(level) ?? 0;
	}

	public List<IRewardItemData>? GetTargetDragonPoolLevelRewardById(int dragonPoolId, int level)
	{
		MingSuInstance dragonPoolInstanceById = GetDragonPoolInstanceById(dragonPoolId);
		if (dragonPoolInstanceById == null)
		{
			return null;
		}
		ItemDict[] dropItemList = dragonPoolInstanceById.GetDropItemList();
		if (dropItemList != null && dropItemList.Length > level)
		{
			RepeatedField<ItemEntry> items = dropItemList[level].Items;
			if (items == null || items.Count == 0)
			{
				return null;
			}
			List<IRewardItemData> list = new List<IRewardItemData>();
			for (int i = 0; i < items.Count; i++)
			{
				ItemEntry val = items[i];
				ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(val.ItemId);
				if (itemConfigData != null)
				{
					list.Add(new RewardItemData
					{
						ItemInfo = itemConfigData,
						Count = val.ItemCount
					});
				}
			}
			return list;
		}
		return null;
	}

	public List<TItem>? GetTargetDragonPoolLevelRewardByIdEx(int dragonPoolId, int level)
	{
		MingSuInstance dragonPoolInstanceById = GetDragonPoolInstanceById(dragonPoolId);
		if (dragonPoolInstanceById == null)
		{
			return null;
		}
		ItemDict[] dropItemList = dragonPoolInstanceById.GetDropItemList();
		if (dropItemList != null && dropItemList.Length > level)
		{
			RepeatedField<ItemEntry> items = dropItemList[level].Items;
			if (items == null || items.Count == 0)
			{
				return null;
			}
			List<TItem> list = new List<TItem>();
			for (int i = 0; i < items.Count; i++)
			{
				ItemEntry val = items[i];
				list.Add(new TItem(new InventoryDefine.GetItemData(val.ItemId, 0), val.ItemCount));
			}
			return list;
		}
		return null;
	}

	public int GetTargetDragonPoolCoreById(int dragonPoolId)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetCoreId() ?? 0;
	}

	public int GetTargetDragonPoolActiveById(int dragonPoolId)
	{
		return GetDragonPoolInstanceById(dragonPoolId)?.GetDragonPoolState() ?? 0;
	}

	public int GetItemCount(int itemId)
	{
		return InventoryModel.Instance.GetItemCountByConfigId(itemId);
	}

	public Nullable GetItemInfoById(int itemId)
	{
		return ConfigItemInfoById.GetConfig(itemId, true);
	}

	public DarkCoastDeliveryLevelData? GetDarkCoastDeliveryDataByLevelPlayId(int levelPlayId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!(GetDragonPoolInstanceById(3) is DarkCoastDeliveryData darkCoastDeliveryData))
		{
			return null;
		}
		List<DarkCoastDeliveryLevelData> levelDataList = darkCoastDeliveryData.GetLevelDataList();
		for (int i = 0; i < levelDataList.Count; i++)
		{
			DarkCoastDeliveryLevelData darkCoastDeliveryLevelData = levelDataList[i];
			DarkCoastDelivery config = darkCoastDeliveryLevelData.Config;
			if (config.LevelPlayId == levelPlayId)
			{
				return darkCoastDeliveryLevelData;
			}
		}
		return null;
	}

	public bool CheckUp(int dragonPoolId)
	{
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		int i = GetTargetDragonPoolLevelById(dragonPoolId);
		int[] goalList = GetDragonPoolInstanceById(dragonPoolId).GetGoalList();
		int targetDragonPoolMaxLevelById = GetTargetDragonPoolMaxLevelById(dragonPoolId);
		int targetDragonPoolCoreCountById = GetTargetDragonPoolCoreCountById(dragonPoolId);
		int num = 0;
		for (; i < targetDragonPoolMaxLevelById; i++)
		{
			int num2 = goalList[i];
			num += num2;
		}
		num -= targetDragonPoolCoreCountById;
		int targetDragonPoolCoreById = GetTargetDragonPoolCoreById(dragonPoolId);
		int itemCount = GetItemCount(targetDragonPoolCoreById);
		Nullable itemInfoById = GetItemInfoById(targetDragonPoolCoreById);
		if (itemCount == 0)
		{
			return false;
		}
		ItemInfo value = itemInfoById.Value;
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
		SetUpData(new UpData
		{
			UseCoreCount = ((itemCount >= num) ? num : itemCount),
			CoreName = (localTextNew ?? "")
		});
		return true;
	}

	public bool CanLevelUp(int dragonPoolId)
	{
		int targetDragonPoolLevelById = GetTargetDragonPoolLevelById(dragonPoolId);
		MingSuInstance dragonPoolInstanceById = GetDragonPoolInstanceById(dragonPoolId);
		if (dragonPoolInstanceById == null)
		{
			return false;
		}
		int needCoreCount = dragonPoolInstanceById.GetNeedCoreCount(targetDragonPoolLevelById);
		int hadCoreCount = dragonPoolInstanceById.GetHadCoreCount();
		int itemCount = GetItemCount(dragonPoolInstanceById.GetCoreId());
		return hadCoreCount + itemCount >= needCoreCount;
	}

	public int GetCanUpPoolId()
	{
		int result = 0;
		foreach (KeyValuePair<int, MingSuInstance> item in DragonPoolInstanceMap)
		{
			int key = item.Key;
			MingSuInstance value = item.Value;
			int dragonPoolLevel = value.GetDragonPoolLevel();
			int num = value.GetNeedCoreCount(dragonPoolLevel) - value.GetHadCoreCount();
			int targetDragonPoolCoreById = GetTargetDragonPoolCoreById(key);
			if (GetItemCount(targetDragonPoolCoreById) >= num)
			{
				result = key;
				break;
			}
		}
		return result;
	}

	private void SetUpData(IUpData upData)
	{
		EConfirmBoxConfigId configId = EConfirmBoxConfigId.MingsuTip;
		UpData = new ConfirmBoxDataNew(configId);
		UpData.SetTextArgs(upData.CoreName, upData.UseCoreCount.ToString());
	}

	public ConfirmBoxDataNew? GetUpData()
	{
		return UpData;
	}

	private void OnCommonItemCountAnyChange(int configId, int count)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Expected I4, but got Unknown
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		if (!MingSuItemIdSet.Contains(configId))
		{
			return;
		}
		Nullable dragonPoolConfigByCoreId = CollectItemConfig.Instance.GetDragonPoolConfigByCoreId(configId);
		if (!dragonPoolConfigByCoreId.HasValue)
		{
			return;
		}
		DragonPool value = dragonPoolConfigByCoreId.Value;
		if (!CheckDragonPoolJustCanLevelUp(value.Id))
		{
			return;
		}
		value = dragonPoolConfigByCoreId.Value;
		if (value.QuestId != 0)
		{
			QuestNewModel instance = QuestNewModel.Instance;
			value = dragonPoolConfigByCoreId.Value;
			int num = (int)instance.GetQuestState(value.QuestId);
			value = dragonPoolConfigByCoreId.Value;
			int[] plotStateListArray = value.GetPlotStateListArray();
			if (plotStateListArray == null || plotStateListArray.Length <= num)
			{
				return;
			}
			int num2 = plotStateListArray[num];
			if (num2 == 0)
			{
				return;
			}
			Nullable mingSuPlotConfigById = CollectItemConfig.Instance.GetMingSuPlotConfigById(num2);
			if (mingSuPlotConfigById.HasValue)
			{
				MingSuPlot value2 = mingSuPlotConfigById.Value;
				if (value2.CanLevelUpTipsLength >= 3)
				{
					value2 = mingSuPlotConfigById.Value;
					string flowListName = value2.CanLevelUpTips(0);
					value2 = mingSuPlotConfigById.Value;
					int flowId = int.Parse(value2.CanLevelUpTips(1));
					value2 = mingSuPlotConfigById.Value;
					int stateId = int.Parse(value2.CanLevelUpTips(2));
					FlowController.Instance.StartFlow(flowListName, flowId, stateId, null, 0L);
				}
			}
		}
		else
		{
			value = dragonPoolConfigByCoreId.Value;
			if (value.CanLevelUpTipsLength == 3)
			{
				value = dragonPoolConfigByCoreId.Value;
				string flowListName2 = value.CanLevelUpTips(0);
				value = dragonPoolConfigByCoreId.Value;
				int flowId2 = int.Parse(value.CanLevelUpTips(1));
				value = dragonPoolConfigByCoreId.Value;
				int stateId2 = int.Parse(value.CanLevelUpTips(2));
				FlowController.Instance.StartFlow(flowListName2, flowId2, stateId2, null, 0L);
			}
		}
	}

	private bool CheckDragonPoolJustCanLevelUp(int dragonPoolId)
	{
		MingSuInstance dragonPoolInstanceById = GetDragonPoolInstanceById(dragonPoolId);
		int[] goalList = dragonPoolInstanceById.GetGoalList();
		int targetDragonPoolCoreCountById = GetTargetDragonPoolCoreCountById(dragonPoolId);
		int itemCount = GetItemCount(dragonPoolInstanceById.GetCoreId());
		int num = targetDragonPoolCoreCountById + itemCount;
		int targetDragonPoolMaxLevelById = GetTargetDragonPoolMaxLevelById(dragonPoolId);
		int targetDragonPoolLevelById = GetTargetDragonPoolLevelById(dragonPoolId);
		int num2 = 0;
		for (int i = targetDragonPoolLevelById; i < targetDragonPoolMaxLevelById; i++)
		{
			int num3 = goalList[i];
			num2 += num3;
			if (num == num2)
			{
				return true;
			}
		}
		return false;
	}

	public static MingSuModel GetOrCreateInstance()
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
		_Instance = new MingSuModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MingSuModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
