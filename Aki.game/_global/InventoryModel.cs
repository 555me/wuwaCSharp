using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using FilterDefine;

[Model(0)]
public class InventoryModel : ModelBase
{
	private string CD_TIME_REASON = "限时物品主动添加倒计时 [ConfigId:{0}, UniqueId:{1}]";

	private int? OutsideUniqueId;

	private int CurrentLockItemUniqueId;

	private ItemViewData? SelectedItemViewData;

	private List<int>? InventoryTabOpenIdList;

	private NormalInventoryDataProxy? _DefaultProxy;

	private InventoryDataProxy? _CurrentProxy;

	private readonly Dictionary<int, Dictionary<int, CommonItemData>> CommonItemMap = new Dictionary<int, Dictionary<int, CommonItemData>>();

	private readonly Dictionary<int, WeaponItemData> WeaponItemMap = new Dictionary<int, WeaponItemData>();

	private readonly Dictionary<int, PhantomItemData> PhantomItemMap = new Dictionary<int, PhantomItemData>();

	private readonly Dictionary<int, CalabashSkinItemData> CalabashSkinItemMap = new Dictionary<int, CalabashSkinItemData>();

	private readonly Dictionary<int, OrnamentItemData> OrnamentItemMap = new Dictionary<int, OrnamentItemData>();

	private readonly Dictionary<InventoryDefine.EItemType, HashSet<CommonItemData>> CommonItemByItemTypeMap = new Dictionary<InventoryDefine.EItemType, HashSet<CommonItemData>>();

	private readonly Dictionary<InventoryDefine.EItemType, HashSet<ItemDataBase>> ItemTypeMap = new Dictionary<InventoryDefine.EItemType, HashSet<ItemDataBase>>();

	private readonly Dictionary<InventoryDefine.EItemMainTypeId, ItemMainTypeMapping> ItemMainTypeMap = new Dictionary<InventoryDefine.EItemMainTypeId, ItemMainTypeMapping>();

	private AcquireData? CurrentAcquireData;

	private readonly HashSet<long> CdTimeStampSet = new HashSet<long>();

	private readonly Dictionary<long, TimerHandle> CdTimeStampHandleMap = new Dictionary<long, TimerHandle>();

	public bool IsConfirmDestruction;

	private int? ItemNeedCount;

	private readonly Dictionary<PhantomSettingType, List<PhantomManageConfigData>> PhantomManageConfig = new Dictionary<PhantomSettingType, List<PhantomManageConfigData>>();

	private HashSet<int>? PhantomManageSelectSet;

	private bool InteractiveItemsFunctionEnable = true;

	private static InventoryModel? _Instance;

	private NormalInventoryDataProxy DefaultProxy => _DefaultProxy ?? (_DefaultProxy = new NormalInventoryDataProxy(this));

	private InventoryDataProxy CurrentProxy
	{
		get
		{
			return _CurrentProxy ?? DefaultProxy;
		}
		set
		{
			_CurrentProxy = value;
		}
	}

	public int GetCurrentLockItemUniqueId => CurrentLockItemUniqueId;

	public static InventoryModel Instance => _Instance;

	public void SetItemNeedCount(int? itemNeedCount)
	{
		ItemNeedCount = itemNeedCount;
	}

	public int? GetItemNeedCount()
	{
		return ItemNeedCount;
	}

	protected override bool OnInit()
	{
		if (InventoryConfig.Instance.GetAllMainTypeConfig().Count <= 0)
		{
			return false;
		}
		SetSelectedTypeIndex(0);
		return true;
	}

	protected override bool OnClear()
	{
		ClearAllItemData();
		foreach (TimerHandle value in CdTimeStampHandleMap.Values)
		{
			TimerSystem.RealTimeInstance.Remove(value);
		}
		CdTimeStampHandleMap.Clear();
		return true;
	}

	public void RefreshItemRedDotSet()
	{
		NewFlagModel instance = NewFlagModel.Instance;
		HashSet<int> newFlagSet = instance.GetNewFlagSet(ELocalStoragePlayerKey.InventoryCommonItemRedDot);
		if (newFlagSet != null && newFlagSet.Count > 0)
		{
			bool flag = false;
			foreach (int item in newFlagSet)
			{
				bool flag2 = false;
				if (GetCommonItemCount(item) <= 0)
				{
					flag2 = true;
				}
				else
				{
					CommonItemData commonItemData = GetCommonItemData(item);
					if (commonItemData != null)
					{
						InventoryDefine.ERedDotDisableRule redDotDisableRule = commonItemData.GetRedDotDisableRule();
						if (redDotDisableRule == InventoryDefine.ERedDotDisableRule.ServerFirstSelect || redDotDisableRule == InventoryDefine.ERedDotDisableRule.None)
						{
							flag2 = true;
						}
					}
				}
				if (flag2)
				{
					instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryCommonItemRedDot, item);
					flag = true;
				}
			}
			if (flag)
			{
				SaveRedDotCommonItemConfigIdList();
			}
		}
		if (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)42) is ServerStorageMap serverStorageMap)
		{
			foreach (KeyValuePair<int, int> item2 in serverStorageMap.GetContainer())
			{
				int key = item2.Key;
				int value = item2.Value;
				bool flag3 = false;
				CommonItemData commonItemData2 = GetCommonItemData(key);
				if (value == 1 && GetCommonItemCount(key) <= 0)
				{
					flag3 = true;
				}
				if (commonItemData2 != null && commonItemData2.GetRedDotDisableRule() != InventoryDefine.ERedDotDisableRule.ServerFirstSelect)
				{
					flag3 = true;
				}
				if (flag3)
				{
					serverStorageMap.Delete(key);
				}
			}
		}
		HashSet<int> newFlagSet2 = instance.GetNewFlagSet(ELocalStoragePlayerKey.InventoryAttributeItemRedDot);
		if (newFlagSet2 == null)
		{
			return;
		}
		bool flag4 = false;
		foreach (int item3 in newFlagSet2)
		{
			AttributeItemData attributeItemData = GetAttributeItemData(item3);
			if (attributeItemData == null)
			{
				instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, item3);
				flag4 = true;
			}
			else if (attributeItemData != null && attributeItemData.GetCount() <= 0)
			{
				instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, item3);
				flag4 = true;
			}
		}
		if (flag4)
		{
			SaveRedDotAttributeItemUniqueIdList();
		}
	}

	public void SetInventoryTabOpenIdList(List<int> idList)
	{
		InventoryTabOpenIdList = idList;
	}

	public List<ItemMainType> GetOpenIdMainTypeConfig()
	{
		return CurrentProxy.GetOpenIdMainTypeConfig();
	}

	public List<ItemMainType> GetOpenIdMainTypeConfigBase()
	{
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<ItemMainType> list = new List<ItemMainType>();
		foreach (int inventoryTabOpenId in InventoryTabOpenIdList)
		{
			Nullable itemMainTypeConfig = InventoryConfig.Instance.GetItemMainTypeConfig(inventoryTabOpenId);
			if (itemMainTypeConfig.HasValue)
			{
				ItemMainType value = itemMainTypeConfig.Value;
				if (value.BShowInInventoryView)
				{
					list.Add(itemMainTypeConfig.Value);
				}
			}
		}
		list.Sort((ItemMainType a, ItemMainType b) => a.SequenceId - b.SequenceId);
		return list;
	}

	public InventoryDefine.EItemMainTypeId? GetCurrentMainTypeId()
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		List<ItemMainType> openIdMainTypeConfig = GetOpenIdMainTypeConfig();
		if (openIdMainTypeConfig.Count <= 0)
		{
			return null;
		}
		int selectedTypeIndex = GetSelectedTypeIndex();
		if (selectedTypeIndex < 0 || selectedTypeIndex >= openIdMainTypeConfig.Count)
		{
			return null;
		}
		ItemMainType val = openIdMainTypeConfig[selectedTypeIndex];
		return (InventoryDefine.EItemMainTypeId)val.Id;
	}

	public bool IsResourceOrMaterialTab()
	{
		InventoryDefine.EItemMainTypeId? currentMainTypeId = GetCurrentMainTypeId();
		if (currentMainTypeId != InventoryDefine.EItemMainTypeId.Material)
		{
			return currentMainTypeId == InventoryDefine.EItemMainTypeId.Collection;
		}
		return true;
	}

	private void AddToItemTypeMap(ItemDataBase itemDataBase)
	{
		InventoryDefine.EItemType? type = itemDataBase.GetType();
		if (!ItemTypeMap.TryGetValue(type.Value, out HashSet<ItemDataBase> value))
		{
			value = new HashSet<ItemDataBase>();
			ItemTypeMap.Add(type.Value, value);
		}
		value.Add(itemDataBase);
	}

	private void RemoveFromItemTypeMap(ItemDataBase itemDataBase)
	{
		InventoryDefine.EItemType? type = itemDataBase.GetType();
		if (ItemTypeMap.TryGetValue(type.Value, out HashSet<ItemDataBase> value))
		{
			value.Remove(itemDataBase);
		}
	}

	private void ClearFromItemTypeMap(InventoryDefine.EItemType itemType)
	{
		ItemTypeMap.Remove(itemType);
	}

	private void AddToItemMainTypeMap(ItemDataBase itemDataBase)
	{
		InventoryDefine.EItemMainTypeId? mainType = itemDataBase.GetMainType();
		if (!ItemMainTypeMap.TryGetValue(mainType.Value, out ItemMainTypeMapping value))
		{
			value = new ItemMainTypeMapping(mainType.Value);
			ItemMainTypeMap.Add(mainType.Value, value);
		}
		value.Add(itemDataBase);
	}

	private void RemoveFromItemMainTypeMap(ItemDataBase itemDataBase)
	{
		InventoryDefine.EItemMainTypeId? mainType = itemDataBase.GetMainType();
		if (ItemMainTypeMap.TryGetValue(mainType.Value, out ItemMainTypeMapping value))
		{
			value.Remove(itemDataBase);
		}
	}

	private void ClearFromItemMainTypeMap(InventoryDefine.EItemMainTypeId itemMainType)
	{
		ItemMainTypeMap.Remove(itemMainType);
	}

	private void AddToCommonItemByItemTypeMap(CommonItemData commonItemData)
	{
		InventoryDefine.EItemType? type = commonItemData.GetType();
		if (!CommonItemByItemTypeMap.TryGetValue(type.Value, out HashSet<CommonItemData> value))
		{
			value = new HashSet<CommonItemData>();
			CommonItemByItemTypeMap[type.Value] = value;
		}
		value.Add(commonItemData);
	}

	private void RemoveFromCommonItemByItemTypeMap(CommonItemData commonItemData)
	{
		InventoryDefine.EItemType? type = commonItemData.GetType();
		if (CommonItemByItemTypeMap.TryGetValue(type.Value, out HashSet<CommonItemData> value))
		{
			value.Remove(commonItemData);
		}
	}

	private void ClearFromCommonItemByItemTypeMap(InventoryDefine.EItemType itemType)
	{
		CommonItemByItemTypeMap.Remove(itemType);
	}

	public void NewCommonItemData(int configId, int count, int uniqueId = 0, long? endTime = null)
	{
		CommonItemData commonItemData = new CommonItemData(configId, uniqueId, count, InventoryDefine.EItemDataType.CommonItem, endTime);
		if (!CommonItemMap.TryGetValue(configId, out Dictionary<int, CommonItemData> value))
		{
			value = new Dictionary<int, CommonItemData>();
		}
		if (!value.TryGetValue(uniqueId, out var _))
		{
			value.TryAdd(uniqueId, commonItemData);
			CommonItemMap.TryAdd(configId, value);
			AddToCommonItemByItemTypeMap(commonItemData);
			AddToItemTypeMap(commonItemData);
			AddToItemMainTypeMap(commonItemData);
			TryAddItemCoolDownTimer(commonItemData);
		}
	}

	public void RemoveCommonItemData(int configId, int uniqueId = 0)
	{
		if (CommonItemMap.TryGetValue(configId, out Dictionary<int, CommonItemData> value) && value.TryGetValue(uniqueId, out var value2))
		{
			value.Remove(uniqueId);
			if (value.Count == 0)
			{
				CommonItemMap.Remove(configId);
			}
			RemoveFromItemTypeMap(value2);
			RemoveFromItemMainTypeMap(value2);
			RemoveFromCommonItemByItemTypeMap(value2);
		}
	}

	public void RemoveCommonItemDataAndSaveNewList(List<InventoryDefine.IGetItemData> commonItemList)
	{
		foreach (InventoryDefine.IGetItemData commonItem in commonItemList)
		{
			RemoveCommonItemData(commonItem.ItemId, commonItem.IncId);
			RemoveNewCommonItem(commonItem.ItemId, commonItem.IncId);
			RemoveRedDotCommonItem(commonItem.ItemId, commonItem.IncId);
		}
		SaveNewCommonItemConfigIdList();
		SaveNewAttributeItemUniqueIdList();
		SaveRedDotCommonItemConfigIdList();
		SaveRedDotAttributeItemUniqueIdList();
	}

	private void TryAddItemCoolDownTimer(CommonItemData itemData)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Expected Obj, but got Unknown
		if (itemData.GetEndTime() <= 0)
		{
			return;
		}
		if (itemData.IsOverTime())
		{
			InventoryController.Instance.InvalidItemRemoveRequest();
			return;
		}
		long endTime = itemData.GetEndTime() + 20;
		if (!CdTimeStampSet.Contains(endTime))
		{
			string text = StringUtils.Format(CD_TIME_REASON, new string[2]
			{
				itemData.GetConfigId().ToString(),
				itemData.GetUniqueId().ToString()
			});
			TimerHandle val = TimerSystem.RealTimeInstance.EmitOnTime((TTimerAction)((float time) =>
			{
				CdTimeStampCheck(endTime);
			}), (double)endTime, (Stat)null, text, true, 1f);
			if (val != null)
			{
				CdTimeStampSet.Add(endTime);
				CdTimeStampHandleMap[endTime] = val;
			}
		}
	}

	private void CdTimeStampCheck(long endTime)
	{
		InventoryController.Instance.InvalidItemRemoveRequest();
		if (CdTimeStampHandleMap.TryGetValue(endTime, out TimerHandle value))
		{
			TimerSystem.RealTimeInstance.Remove(value);
			CdTimeStampHandleMap.Remove(endTime);
		}
		CdTimeStampSet.Remove(endTime);
	}

	public CommonItemData? GetCommonItemData(int configId, int uniqueId = 0)
	{
		if (!CommonItemMap.TryGetValue(configId, out Dictionary<int, CommonItemData> value))
		{
			return null;
		}
		if (!value.TryGetValue(uniqueId, out var value2))
		{
			return null;
		}
		if (!value2.IsValid())
		{
			return null;
		}
		return value2;
	}

	public List<CommonItemData> GetAllCommonItemDataByConfigId(int configId)
	{
		List<CommonItemData> list = new List<CommonItemData>();
		if (!CommonItemMap.TryGetValue(configId, out Dictionary<int, CommonItemData> value))
		{
			return list;
		}
		foreach (CommonItemData item in new List<CommonItemData>(value.Values))
		{
			if (item.IsValid())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<ItemDataBase> GetItemDataBaseByConfigId(int configId)
	{
		return InventoryConfig.Instance.GetItemDataTypeByConfigId(configId) switch
		{
			InventoryDefine.EItemDataType.WeaponItem => new List<ItemDataBase>(GetAllWeaponItemDataByConfigId(configId)), 
			InventoryDefine.EItemDataType.PhantomItem => new List<ItemDataBase>(GetAllPhantomItemDataByConfigId(configId)), 
			_ => new List<ItemDataBase>(GetAllCommonItemDataByConfigId(configId)), 
		};
	}

	public List<PhantomItemData> GetAllPhantomItemDataByConfigId(int configId)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData item in GetAllPhantomItemDataIterator())
		{
			if (item.GetConfigId() == configId)
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<WeaponItemData> GetAllWeaponItemDataByConfigId(int configId)
	{
		List<WeaponItemData> list = new List<WeaponItemData>();
		foreach (WeaponItemData weaponItemData in GetWeaponItemDataList())
		{
			if (weaponItemData.GetConfigId() == configId)
			{
				list.Add(weaponItemData);
			}
		}
		return list;
	}

	public List<WeaponItemData> GetAllWeaponItemDataByQualityAndType(int quality, int weaponType)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<WeaponItemData> list = new List<WeaponItemData>();
		foreach (WeaponItemData weaponItemData in GetWeaponItemDataList())
		{
			if (quality != 0 && weaponItemData.GetQuality() != quality)
			{
				continue;
			}
			if (weaponType != 0)
			{
				WeaponConf weaponConfig = weaponItemData.WeaponConfig;
				if (weaponConfig.WeaponType != weaponType)
				{
					continue;
				}
			}
			list.Add(weaponItemData);
		}
		return list;
	}

	public int GetCommonItemCount(int configId, int uniqueId = 0)
	{
		return CurrentProxy.GetCommonItemCount(configId, uniqueId);
	}

	public int GetCommonItemCountBase(int configId, int uniqueId = 0)
	{
		return GetCommonItemData(configId, uniqueId)?.GetCount() ?? 0;
	}

	public void NewWeaponItemData(int configId, int uniqueId, int functionValue)
	{
		if (!WeaponItemMap.ContainsKey(uniqueId))
		{
			WeaponItemData weaponItemData = new WeaponItemData(configId, uniqueId, functionValue, InventoryDefine.EItemDataType.WeaponItem);
			WeaponItemMap.TryAdd(uniqueId, weaponItemData);
			AddToItemTypeMap(weaponItemData);
			AddToItemMainTypeMap(weaponItemData);
		}
	}

	public void RemoveWeaponItemData(int uniqueId)
	{
		if (WeaponItemMap.TryGetValue(uniqueId, out WeaponItemData value))
		{
			WeaponItemMap.Remove(uniqueId);
			RemoveFromItemTypeMap(value);
			RemoveFromItemMainTypeMap(value);
		}
	}

	public void RemoveWeaponItemDataAndSaveNewList(IReadOnlyList<int> weaponUniqueIdList)
	{
		foreach (int weaponUniqueId in weaponUniqueIdList)
		{
			RemoveWeaponItemData(weaponUniqueId);
			RemoveNewAttributeItem(weaponUniqueId);
			RemoveRedDotAttributeItem(weaponUniqueId);
		}
		SaveNewAttributeItemUniqueIdList();
		SaveRedDotAttributeItemUniqueIdList();
	}

	public WeaponItemData? GetWeaponItemData(int uniqueId)
	{
		WeaponItemMap.TryGetValue(uniqueId, out WeaponItemData value);
		return value;
	}

	public void NewPhantomItemData(int configId, int uniqueId, int functionValue, int stackCount = 0, long addTime = 0L)
	{
		if (!PhantomItemMap.ContainsKey(uniqueId))
		{
			PhantomItemData phantomItemData = new PhantomItemData(configId, uniqueId, functionValue, InventoryDefine.EItemDataType.PhantomItem);
			if (stackCount > 0)
			{
				phantomItemData.SetStackCount(stackCount);
			}
			if (addTime > 0)
			{
				phantomItemData.SetAddTime(addTime);
			}
			PhantomItemMap[uniqueId] = phantomItemData;
			AddToItemTypeMap(phantomItemData);
			AddToItemMainTypeMap(phantomItemData);
		}
	}

	public void UpdatePhantomItemData(PhantomItem phantomItemInfo, string reason = "")
	{
		int id = phantomItemInfo.Id;
		int incrId = phantomItemInfo.IncrId;
		int funcValue = phantomItemInfo.FuncValue;
		int stackCount = phantomItemInfo.StackCount;
		long addTime = phantomItemInfo.AddTime;
		PhantomItemData value;
		if (PhantomStackUtil.IsUpdateInfoRemoved(phantomItemInfo))
		{
			string reason2 = (string.IsNullOrEmpty(reason) ? "UpdateWithZeroStackCount" : ("UpdateWithZeroStackCount:" + reason));
			RemovePhantomItemDataAndNotify(new int[1] { incrId }, reason2);
		}
		else if (PhantomItemMap.TryGetValue(incrId, out value) && value.GetConfigId() == id)
		{
			value.GetStackCount();
			value.SetFunctionValue(funcValue);
			value.SetStackCount(stackCount);
			if (addTime > 0)
			{
				value.SetAddTime(addTime);
			}
		}
		else
		{
			RemovePhantomItemData(incrId);
			NewPhantomItemData(id, incrId, funcValue, stackCount, addTime);
		}
	}

	public void RemovePhantomItemData(int uniqueId)
	{
		if (PhantomItemMap.TryGetValue(uniqueId, out PhantomItemData value))
		{
			PhantomItemMap.Remove(uniqueId);
			RemoveFromItemTypeMap(value);
			RemoveFromItemMainTypeMap(value);
		}
	}

	public void RemovePhantomItemDataAndSaveNewList(IReadOnlyList<int> phantomUniqueIdList)
	{
		foreach (int phantomUniqueId in phantomUniqueIdList)
		{
			RemovePhantomItemData(phantomUniqueId);
			RemoveNewAttributeItem(phantomUniqueId);
			RemoveRedDotAttributeItem(phantomUniqueId);
		}
		SaveNewAttributeItemUniqueIdList();
		SaveRedDotAttributeItemUniqueIdList();
	}

	public void RemovePhantomItemDataAndNotify(IReadOnlyList<int> phantomUniqueIdList, string reason = "")
	{
		RemovePhantomItemDataAndSaveNewList(phantomUniqueIdList);
		EventSystem.Instance.Emit(EEventName.OnRemovePhantomItem, phantomUniqueIdList);
	}

	public PhantomItemData? GetPhantomItemData(int uniqueId)
	{
		PhantomItemMap.TryGetValue(uniqueId, out PhantomItemData value);
		return value;
	}

	public void NewCalabashSkinItemData(int configId)
	{
		if (!CalabashSkinItemMap.ContainsKey(configId))
		{
			CalabashSkinItemData calabashSkinItemData = new CalabashSkinItemData(configId, 1, InventoryDefine.EItemDataType.CalabashSkinItem);
			CalabashSkinItemMap[configId] = calabashSkinItemData;
			AddToItemTypeMap(calabashSkinItemData);
			AddToItemMainTypeMap(calabashSkinItemData);
		}
	}

	public void NewOrnamentItemData(int configId)
	{
		if (!OrnamentItemMap.ContainsKey(configId))
		{
			OrnamentItemData ornamentItemData = new OrnamentItemData(configId, 1, InventoryDefine.EItemDataType.OrnamentItem);
			OrnamentItemMap[configId] = ornamentItemData;
			AddToItemTypeMap(ornamentItemData);
			AddToItemMainTypeMap(ornamentItemData);
		}
	}

	public void ClearCommonItemData()
	{
		foreach (Dictionary<int, CommonItemData> value in CommonItemMap.Values)
		{
			foreach (CommonItemData value2 in value.Values)
			{
				InventoryDefine.EItemMainTypeId? mainType = value2.GetMainType();
				InventoryDefine.EItemType? type = value2.GetType();
				ClearFromItemMainTypeMap(mainType.Value);
				ClearFromItemTypeMap(type.Value);
				ClearFromCommonItemByItemTypeMap(type.Value);
			}
		}
		CommonItemMap.Clear();
	}

	public void ClearWeaponItemData()
	{
		foreach (WeaponItemData value in WeaponItemMap.Values)
		{
			InventoryDefine.EItemMainTypeId? mainType = value.GetMainType();
			InventoryDefine.EItemType? type = value.GetType();
			ClearFromItemMainTypeMap(mainType.Value);
			ClearFromItemTypeMap(type.Value);
		}
		WeaponItemMap.Clear();
	}

	public void ClearPhantomItemData()
	{
		foreach (PhantomItemData value in PhantomItemMap.Values)
		{
			InventoryDefine.EItemMainTypeId? mainType = value.GetMainType();
			InventoryDefine.EItemType? type = value.GetType();
			ClearFromItemMainTypeMap(mainType.Value);
			ClearFromItemTypeMap(type.Value);
		}
		PhantomItemMap.Clear();
	}

	public void ClearCalabashSkinItemData()
	{
		foreach (CalabashSkinItemData value in CalabashSkinItemMap.Values)
		{
			InventoryDefine.EItemMainTypeId? mainType = value.GetMainType();
			InventoryDefine.EItemType? type = value.GetType();
			ClearFromItemMainTypeMap(mainType.Value);
			ClearFromItemTypeMap(type.Value);
		}
		CalabashSkinItemMap.Clear();
	}

	public void ClearOrnamentItemData()
	{
		foreach (OrnamentItemData value in OrnamentItemMap.Values)
		{
			InventoryDefine.EItemMainTypeId? mainType = value.GetMainType();
			InventoryDefine.EItemType? type = value.GetType();
			ClearFromItemMainTypeMap(mainType.Value);
			ClearFromItemTypeMap(type.Value);
		}
		OrnamentItemMap.Clear();
	}

	public void ClearAllItemData()
	{
		ClearCommonItemData();
		ClearWeaponItemData();
		ClearPhantomItemData();
		ClearCalabashSkinItemData();
		ClearOrnamentItemData();
		ItemTypeMap.Clear();
		ItemMainTypeMap.Clear();
		CommonItemByItemTypeMap.Clear();
	}

	public AttributeItemData? GetAttributeItemData(int uniqueId)
	{
		AttributeItemData attributeItemData = GetWeaponItemData(uniqueId);
		if (attributeItemData == null)
		{
			attributeItemData = GetPhantomItemData(uniqueId);
		}
		if (attributeItemData == null)
		{
			attributeItemData = DangoAbyssModel.Instance.GetPluginItemInfoById(uniqueId);
		}
		return attributeItemData;
	}

	public List<WeaponItemData> GetWeaponItemDataList()
	{
		List<WeaponItemData> list = new List<WeaponItemData>();
		foreach (WeaponItemData item in GetAllWeaponItemDataIterator())
		{
			if (!WeaponModel.Instance.IsWeaponUsedByUncommonRole(item.GetUniqueId()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<PhantomItemData> GetPhantomItemDataList()
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData value in PhantomItemMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public List<PhantomItemData> GetUnEquipPhantomItemDataList()
	{
		List<PhantomItemData> phantomItemDataList = GetPhantomItemDataList();
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData item in phantomItemDataList)
		{
			if (!PhantomBattleController.Instance.CheckIsEquip(item.GetUniqueId()))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<PhantomItemData> GetPhantomItemDataListByPhantomItemId(int itemId)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData value in PhantomItemMap.Values)
		{
			if (value.GetConfigId() == itemId)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<PhantomItemData> GetPhantomItemDataListByPhantomItem(List<PhantomItem> phantomItemList)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItem phantomItem in phantomItemList)
		{
			PhantomItemData phantomItemDataByPhantomItem = GetPhantomItemDataByPhantomItem(phantomItem);
			list.Add(phantomItemDataByPhantomItem);
		}
		return list;
	}

	public PhantomItemData GetPhantomItemDataByPhantomItem(PhantomItem data)
	{
		PhantomItemData phantomItemData = new PhantomItemData(data.Id, data.IncrId, data.FuncValue, InventoryDefine.EItemDataType.PhantomItem);
		phantomItemData.SetFetterGroupId(data.FetterGroupId);
		return phantomItemData;
	}

	public List<PhantomItemData> GetPhantomItemDataListByAddCountItemInfo(IEnumerable<AddCountItemInfo> items)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (AddCountItemInfo item2 in items)
		{
			PhantomItemData item = new PhantomItemData(item2.Id, item2.IncrId, 0, InventoryDefine.EItemDataType.PhantomItem);
			list.Add(item);
		}
		return list;
	}

	public List<CommonItemData> GetCommonItemDataList()
	{
		List<CommonItemData> list = new List<CommonItemData>();
		foreach (Dictionary<int, CommonItemData> value in CommonItemMap.Values)
		{
			foreach (CommonItemData value2 in value.Values)
			{
				if (value2.IsValid())
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public List<CommonItemData> GetCommonItemByItemType(InventoryDefine.EItemType itemType)
	{
		if (!CommonItemByItemTypeMap.TryGetValue(itemType, out HashSet<CommonItemData> value))
		{
			return new List<CommonItemData>();
		}
		List<CommonItemData> list = new List<CommonItemData>();
		foreach (CommonItemData item in value)
		{
			if (item.IsValid())
			{
				list.Add(item);
			}
		}
		return list;
	}

	public List<CommonItemData> GetCommonItemByShowType(InventoryDefine.EShowType showType)
	{
		List<CommonItemData> list = new List<CommonItemData>();
		foreach (Dictionary<int, CommonItemData> value in CommonItemMap.Values)
		{
			foreach (CommonItemData value2 in value.Values)
			{
				if (value2.GetShowTypeList().Contains((int)showType) && value2.IsValid())
				{
					list.Add(value2);
				}
			}
		}
		return list;
	}

	public List<WeaponItemData> GetWeaponItemByItemType(InventoryDefine.EItemType itemType)
	{
		List<WeaponItemData> list = new List<WeaponItemData>();
		foreach (WeaponItemData weaponItemData in GetWeaponItemDataList())
		{
			if (weaponItemData.GetType() == itemType)
			{
				list.Add(weaponItemData);
			}
		}
		return list;
	}

	public List<PhantomItemData> GetPhantomItemByItemType(InventoryDefine.EItemType itemType)
	{
		List<PhantomItemData> list = new List<PhantomItemData>();
		foreach (PhantomItemData value in PhantomItemMap.Values)
		{
			if (value.GetType() == itemType)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<ItemDataBase> GetItemDataBase(InventoryDefine.IGetItemData getItemData)
	{
		int incId = getItemData.IncId;
		if (incId > 0)
		{
			return new List<ItemDataBase> { GetAttributeItemData(incId) };
		}
		return GetItemDataBaseByConfigId(getItemData.ItemId);
	}

	public ItemMainTypeMapping? GetItemMainTypeMapping(InventoryDefine.EItemMainTypeId mainType)
	{
		ItemMainTypeMap.TryGetValue(mainType, out ItemMainTypeMapping value);
		return value;
	}

	public HashSet<ItemDataBase> GetItemDataBaseByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return CurrentProxy.GetItemDataBaseByMainType(mainType);
	}

	public HashSet<ItemDataBase> GetItemDataBaseByMainTypeBase(InventoryDefine.EItemMainTypeId mainType)
	{
		HashSet<ItemDataBase> hashSet = new HashSet<ItemDataBase>();
		if (!ItemMainTypeMap.TryGetValue(mainType, out ItemMainTypeMapping value))
		{
			return hashSet;
		}
		foreach (ItemDataBase item in value.GetSet())
		{
			if (item.IsValid())
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	public int GetInventoryItemGridCountByMainType(InventoryDefine.EItemMainTypeId mainType)
	{
		return CurrentProxy.GetInventoryItemGridCountByMainType(mainType);
	}

	public int GetInventoryItemGridCountByMainTypeBase(InventoryDefine.EItemMainTypeId mainType)
	{
		HashSet<ItemDataBase> itemDataBaseByMainTypeBase = GetItemDataBaseByMainTypeBase(mainType);
		int num = 0;
		foreach (ItemDataBase item in itemDataBaseByMainTypeBase)
		{
			if (item.GetType() == InventoryDefine.EItemType.Virtual)
			{
				continue;
			}
			if (item is CommonItemData)
			{
				int maxStackCount = item.GetMaxStackCount();
				if (maxStackCount > 0)
				{
					num += (int)Math.Ceiling((float)item.GetCount() / (float)maxStackCount);
				}
			}
			else
			{
				num++;
			}
		}
		return num;
	}

	public HashSet<ItemDataBase> GetItemDataBaseByItemType(InventoryDefine.EItemType itemType)
	{
		HashSet<ItemDataBase> hashSet = new HashSet<ItemDataBase>();
		if (!ItemTypeMap.TryGetValue(itemType, out HashSet<ItemDataBase> value))
		{
			return hashSet;
		}
		foreach (ItemDataBase item in value)
		{
			if (item.IsValid())
			{
				hashSet.Add(item);
			}
		}
		return hashSet;
	}

	private Dictionary<int, WeaponItemData>.ValueCollection GetAllWeaponItemDataIterator()
	{
		return WeaponItemMap.Values;
	}

	public Dictionary<int, PhantomItemData>.ValueCollection GetAllPhantomItemDataIterator()
	{
		return PhantomItemMap.Values;
	}

	public void SetSelectedItemViewData(ItemViewData? itemViewData)
	{
		SelectedItemViewData = itemViewData;
	}

	public void SetCurrentLockItemUniqueId(int uniqueId)
	{
		CurrentLockItemUniqueId = uniqueId;
	}

	public ItemViewData? GetSelectedItemData()
	{
		return SelectedItemViewData;
	}

	public void SetSelectedTypeIndex(int index)
	{
		CurrentProxy.SetSelectedTypeIndex(index);
	}

	public int GetSelectedTypeIndex()
	{
		return CurrentProxy.GetSelectedTypeIndex();
	}

	public void SetOutsideUniqueId(int uniqueId)
	{
		OutsideUniqueId = uniqueId;
	}

	public int? GetOutsideUniqueId()
	{
		return OutsideUniqueId;
	}

	public void ClearOutsideUniqueId()
	{
		OutsideUniqueId = null;
	}

	public int GetItemCountByConfigId(int itemConfigId, int uniqueId = 0)
	{
		return CurrentProxy.GetItemCountByConfigId(itemConfigId, uniqueId);
	}

	public int GetItemCountByConfigIdBase(int itemConfigId, int uniqueId = 0)
	{
		if (Enum.IsDefined(typeof(EItemId), itemConfigId))
		{
			return PlayerInfoModel.Instance.GetPlayerMoney(itemConfigId);
		}
		return InventoryConfig.Instance.GetItemDataTypeByConfigId(itemConfigId) switch
		{
			InventoryDefine.EItemDataType.WeaponItem => GetWeaponItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.PhantomItem => GetPhantomItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.CardItem => GetCardItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.RogueCurrency => GetRogueCurrencyItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.RogueResCurrency => GetRogueResCurrencyItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.RoverRogueCurrency => GetRoverRogueCurrencyItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.WeaponSkinItem => GetWeaponSkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.RoleSkinItem => GetRoleSkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.PlayerHeadItem => GetPlayerHeadItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.FlySkinItem => GetFlySkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.PhantomArenaCard => GetPhantomArenaCardCount(itemConfigId), 
			InventoryDefine.EItemDataType.CalabashSkinItem => GetCalabashSkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.MotorStickerItem => GetMotorSkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.MotorSkinItem => GetOwnedMotorSkinCount(itemConfigId), 
			InventoryDefine.EItemDataType.MechaModelItem => GetMechaModelItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.MechaPartItem => GetMechaPartItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.MechaDyeColorItem => GetMechaDyeColorItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.MechaChromaItem => GetMechaChromaItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.FurnitureItem => GetFurnitureItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.OrnamentItem => GetOrnamentItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.PinballRoleItem => GetPinballRoleItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.PinballWeaponItem => GetPinballWeaponItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.DiceGameDiceItem => GetDiceGameDiceItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.DiceGameBadgeItem => GetDiceGameBadgeItemCount(itemConfigId), 
			InventoryDefine.EItemDataType.DiceGameCoreBadgeItem => GetDiceGameCoreBadgeItemCount(itemConfigId), 
			_ => GetCommonItemCount(itemConfigId, uniqueId), 
		};
	}

	public List<IGetWayItemData> GetGetWayDataList(int itemId)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		ItemConfig itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		if (itemConfigData.ItemAccess == null || itemConfigData.ItemAccess.Length == 0)
		{
			return new List<IGetWayItemData>();
		}
		List<IGetWayItemData> list = new List<IGetWayItemData>();
		int[] itemAccess = itemConfigData.ItemAccess;
		foreach (int getWayId in itemAccess)
		{
			Nullable configById = GetWayConfig.Instance.GetConfigById(getWayId);
			if (configById.HasValue)
			{
				int id = getWayId;
				AccessPath value = configById.Value;
				int type = value.Type;
				value = configById.Value;
				string description = value.Description;
				value = configById.Value;
				GetWayItemData item = new GetWayItemData(id, (EGetWayItemType)type, description, value.SortIndex, () =>
				{
					SkipTaskManager.RunByConfigId(getWayId, itemId);
				});
				list.Add(item);
			}
		}
		list.Sort((IGetWayItemData aGetWayData, IGetWayItemData bGetWayData) =>
		{
			int sortIndex = aGetWayData.SortIndex;
			int sortIndex2 = bGetWayData.SortIndex;
			return (sortIndex == sortIndex2) ? (bGetWayData.Id - aGetWayData.Id) : (sortIndex2 - sortIndex);
		});
		return list;
	}

	private int GetWeaponItemCount(int configId)
	{
		int num = 0;
		foreach (WeaponItemData weaponItemData in GetWeaponItemDataList())
		{
			if (weaponItemData.GetConfigId() == configId)
			{
				num++;
			}
		}
		return num;
	}

	private int GetRogueCurrencyItemCount(int configId)
	{
		return RoguelikeModel.Instance.GetRoguelikeInventoryCurrency(configId);
	}

	private int GetRogueResCurrencyItemCount(int configId)
	{
		return ActivityPermanentRogueModel.Instance.GetCurrency(configId);
	}

	private int GetRoverRogueCurrencyItemCount(int configId)
	{
		return RoverlikeModel.Instance.GetCurrency(configId);
	}

	private int GetWeaponSkinCount(int configId)
	{
		return WeaponSkinModel.Instance.GetSkinCountById(configId);
	}

	private int GetRoleSkinCount(int configId)
	{
		return RoleSkinModel.Instance.GetSkinCountById(configId);
	}

	private int GetFlySkinCount(int configId)
	{
		return FlySkinModel.Instance.GetFlySkinItemCount(configId);
	}

	private int GetMotorSkinCount(int configId)
	{
		EOutLookState stickerState = MotorcycleDiyModel.Instance.GetStickerState(configId);
		if (stickerState == EOutLookState.IsEquipped || stickerState == EOutLookState.CanEquipped)
		{
			return 1;
		}
		return 0;
	}

	private int GetOwnedMotorSkinCount(int configId)
	{
		return MotorcycleDiyModel.Instance.HasSkin(configId) ? 1 : 0;
	}

	private int GetMechaModelItemCount(int configId)
	{
		return MechaSystemModel.Instance.GetDiyData().IsModelOwned(configId) ? 1 : 0;
	}

	private int GetMechaPartItemCount(int configId)
	{
		return MechaSystemModel.Instance.GetDiyData().IsPartOwned(configId) ? 1 : 0;
	}

	private int GetMechaDyeColorItemCount(int configId)
	{
		return MechaSystemModel.Instance.GetDiyData().IsDyeColorOwned(configId) ? 1 : 0;
	}

	private int GetMechaChromaItemCount(int configId)
	{
		return MechaSystemModel.Instance.GetDiyData().IsChromaOwned(configId) ? 1 : 0;
	}

	private int GetPhantomArenaCardCount(int configId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		if (!PhantomArenaModel.Instance.IsCardUnlock(configId))
		{
			return 0;
		}
		PhantomBattleCard phantomBattleCardConfig = PhantomArenaConfig.Instance.GetPhantomBattleCardConfig(configId);
		return phantomBattleCardConfig.CardGroupNum;
	}

	private int GetCalabashSkinCount(int configId)
	{
		return CalabashSkinModel.Instance.GetSkinCountById(configId);
	}

	private int GetFurnitureItemCount(int configId)
	{
		return FurnitureModel.Instance.GetIsFurnitureUnlockById(configId) ? 1 : 0;
	}

	private int GetOrnamentItemCount(int configId)
	{
		return RoleOrnamentModel.Instance.GetOrnamentCountById(configId);
	}

	private int GetPinballRoleItemCount(int configId)
	{
		return PinballModel.Instance.IsRoleUnlock(configId) ? 1 : 0;
	}

	private int GetPinballWeaponItemCount(int configId)
	{
		return PinballModel.Instance.GetWeaponItemCount(configId);
	}

	private int GetDiceGameDiceItemCount(int configId)
	{
		return DiceGameModel.Instance.GetDiceItemCount(configId);
	}

	private int GetDiceGameBadgeItemCount(int configId)
	{
		return DiceGameModel.Instance.GetBadgeItemCount(configId);
	}

	private int GetDiceGameCoreBadgeItemCount(int configId)
	{
		return DiceGameModel.Instance.GetCoreBadgeItemCount(configId);
	}

	private int GetPhantomItemCount(int configId)
	{
		int num = 0;
		foreach (PhantomItemData item in GetAllPhantomItemDataIterator())
		{
			if (item.GetConfigId() == configId)
			{
				num++;
			}
		}
		return num;
	}

	private int GetPlayerHeadItemCount(int configId)
	{
		PlayerHeadData playerHeadData = PersonalModel.Instance.GetPlayerHeadData(configId);
		if (playerHeadData != null && !playerHeadData.Lock)
		{
			return 1;
		}
		return 0;
	}

	private int GetCardItemCount(int configId)
	{
		List<PersonalCardData> cardDataList = PersonalModel.Instance.GetCardDataList();
		int count = cardDataList.Count;
		for (int i = 0; i < count; i++)
		{
			PersonalCardData personalCardData = cardDataList[i];
			if (personalCardData.CardId == configId && personalCardData.IsUnLock)
			{
				return 1;
			}
		}
		return 0;
	}

	public bool TryAddNewCommonItem(int configId, int uniqueId = 0)
	{
		if (uniqueId != 0)
		{
			return TryAddNewAttributeItem(uniqueId);
		}
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryCommonItem, configId))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.InventoryCommonItem, configId);
		EventSystem.Instance.Emit(EEventName.OnGetNewItem, configId);
		return true;
	}

	public bool TryAddNewAttributeItem(int uniqueId)
	{
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryAttributeItem, uniqueId))
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.InventoryAttributeItem, uniqueId);
		EventSystem.Instance.Emit(EEventName.OnGetNewItem, uniqueId);
		return true;
	}

	public bool RemoveNewCommonItem(int configId, int uniqueId = 0)
	{
		if (uniqueId != 0)
		{
			return RemoveNewAttributeItem(uniqueId);
		}
		return NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryCommonItem, configId);
	}

	public bool RemoveNewAttributeItem(int uniqueId)
	{
		return NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryAttributeItem, uniqueId);
	}

	public bool SaveNewCommonItemConfigIdList()
	{
		return NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.InventoryCommonItem);
	}

	public bool SaveNewAttributeItemUniqueIdList()
	{
		return NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.InventoryAttributeItem);
	}

	public bool IsNewCommonItem(int configId, int uniqueId = 0)
	{
		if (uniqueId != 0)
		{
			return IsNewAttributeItem(uniqueId);
		}
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryCommonItem, configId);
	}

	public bool IsNewAttributeItem(int uniqueId)
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryAttributeItem, uniqueId);
	}

	public HashSet<int>? GetNewAttributeItemUniqueIdList()
	{
		return NewFlagModel.Instance.GetNewFlagSet(ELocalStoragePlayerKey.InventoryAttributeItem);
	}

	public bool TryAddRedDotCommonItem(int configId, int uniqueId = 0)
	{
		CommonItemData commonItemData = GetCommonItemData(configId, uniqueId);
		if (commonItemData == null)
		{
			return false;
		}
		InventoryDefine.ERedDotDisableRule redDotDisableRule = commonItemData.GetRedDotDisableRule();
		if (redDotDisableRule == InventoryDefine.ERedDotDisableRule.None)
		{
			return false;
		}
		if (uniqueId != 0)
		{
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, uniqueId);
			return true;
		}
		if (redDotDisableRule == InventoryDefine.ERedDotDisableRule.ServerFirstSelect)
		{
			TryAddCommonItemServerFirstSelectRedDot(configId);
		}
		else
		{
			NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.InventoryCommonItemRedDot, configId);
		}
		return true;
	}

	private void TryAddCommonItemServerFirstSelectRedDot(int itemId)
	{
		ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)42) as ServerStorageMap;
		if (!serverStorageMap.Has(itemId))
		{
			serverStorageMap.Set(itemId, 1);
		}
	}

	private bool TryClearCommonItemServerFirstSelectRedDot(int itemId)
	{
		ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)42) as ServerStorageMap;
		if (serverStorageMap.Get(itemId) == 1)
		{
			serverStorageMap.Set(itemId, 0);
			return true;
		}
		return false;
	}

	public bool HasCommonItemServerFirstSelectRedDot(int itemId)
	{
		if (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)42) is ServerStorageMap serverStorageMap)
		{
			return serverStorageMap.Get(itemId) == 1;
		}
		return false;
	}

	public bool HasAnyCommonItemServerFirstSelectRedDot()
	{
		if (!(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)42) is ServerStorageMap serverStorageMap))
		{
			return false;
		}
		foreach (int value in serverStorageMap.GetContainer().Values)
		{
			if (value == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool TryAddRedDotAttributeItem(int uniqueId)
	{
		if (NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, uniqueId))
		{
			return false;
		}
		AttributeItemData attributeItemData = GetAttributeItemData(uniqueId);
		if (attributeItemData == null)
		{
			return false;
		}
		if (attributeItemData.GetRedDotDisableRule() == InventoryDefine.ERedDotDisableRule.None)
		{
			return false;
		}
		NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, uniqueId);
		return true;
	}

	public bool HasRedDot()
	{
		NewFlagModel instance = NewFlagModel.Instance;
		HashSet<int> newFlagSet = instance.GetNewFlagSet(ELocalStoragePlayerKey.InventoryCommonItemRedDot);
		int num = 0;
		if (newFlagSet != null)
		{
			num = newFlagSet.Count;
		}
		int num2 = 0;
		HashSet<int> newFlagSet2 = instance.GetNewFlagSet(ELocalStoragePlayerKey.InventoryAttributeItemRedDot);
		if (newFlagSet2 != null)
		{
			num2 = newFlagSet2.Count;
		}
		if (num <= 0 && num2 <= 0)
		{
			return HasAnyCommonItemServerFirstSelectRedDot();
		}
		return true;
	}

	public bool IsMainTypeHasRedDot(InventoryDefine.EItemMainTypeId itemMainType)
	{
		return GetItemMainTypeMapping(itemMainType)?.HasRedDot() ?? false;
	}

	public bool IsCommonItemHasRedDot(int configId, int uniqueId = 0)
	{
		if (uniqueId != 0)
		{
			return IsAttributeItemHasRedDot(uniqueId);
		}
		if (!NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryCommonItemRedDot, configId))
		{
			return HasCommonItemServerFirstSelectRedDot(configId);
		}
		return true;
	}

	public bool IsAttributeItemHasRedDot(int uniqueId)
	{
		return NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, uniqueId);
	}

	public bool RemoveRedDotCommonItem(int configId, int uniqueId = 0)
	{
		if (uniqueId != 0)
		{
			return RemoveRedDotAttributeItem(uniqueId);
		}
		bool flag = NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryCommonItemRedDot, configId);
		bool flag2 = TryClearCommonItemServerFirstSelectRedDot(configId);
		if (flag | flag2)
		{
			EventSystem.Instance.Emit(EEventName.OnRemoveItemRedDot);
			return true;
		}
		return false;
	}

	public bool RemoveRedDotAttributeItem(int uniqueId)
	{
		if (!NewFlagModel.Instance.RemoveNewFlag(ELocalStoragePlayerKey.InventoryAttributeItemRedDot, uniqueId))
		{
			return false;
		}
		EventSystem.Instance.Emit(EEventName.OnRemoveItemRedDot);
		return true;
	}

	public bool SaveRedDotCommonItemConfigIdList()
	{
		return NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.InventoryCommonItemRedDot);
	}

	public bool SaveRedDotAttributeItemUniqueIdList()
	{
		return NewFlagModel.Instance.SaveNewFlagConfig(ELocalStoragePlayerKey.InventoryAttributeItemRedDot);
	}

	public void SetAcquireData(AcquireData? acquireData)
	{
		CurrentAcquireData = acquireData;
	}

	public AcquireData? GetAcquireData()
	{
		return CurrentAcquireData;
	}

	public bool CheckIsCoinEnough(int coinItemId, IList<OneItemConfig> matList)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		foreach (OneItemConfig mat in matList)
		{
			OneItemConfig current = mat;
			if (current.ItemId == coinItemId)
			{
				return GetItemCountByConfigId(coinItemId) >= current.Count;
			}
		}
		return true;
	}

	public bool GetPhantomManageConfigClear()
	{
		return PhantomManageConfig.Count == 0;
	}

	public List<PhantomManageConfigData> GetPhantomManageConfigByType(PhantomSettingType type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (PhantomManageConfig.Count == 0 || !PhantomManageConfig.ContainsKey(type))
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)76, "批量管理方案未初始化", default(ReadOnlySpan<(string, object)>));
			return new List<PhantomManageConfigData>();
		}
		return PhantomManageConfig[type];
	}

	public PhantomManageConfigData? GetPhantomManageConfigByTypeAndIndex(PhantomSettingType type, int index)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhantomManageConfigData item in GetPhantomManageConfigByType(type))
		{
			if (item.GetIndex() == index)
			{
				return item;
			}
		}
		Log.Instance.Error((ELogModule)53, (ELogAuthor)76, "批量管理方案未初始化", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public void UpdatePhantomManageConfig(PhantomSettingType type, PhantomSettingUpdateResponse response)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		OnePhantomSetting setting = response.Setting;
		if (!PhantomManageConfig.TryGetValue(type, out List<PhantomManageConfigData> value))
		{
			Log.Instance.Error((ELogModule)53, (ELogAuthor)76, "批量管理方案更新失败", default(ReadOnlySpan<(string, object)>));
			return;
		}
		int index = setting.Index;
		foreach (PhantomManageConfigData item in value)
		{
			int index2 = item.GetIndex();
			if (index == index2)
			{
				item.Parse(setting);
				break;
			}
		}
	}

	public void CoverAllPhantomManageConfig(IEnumerable<PhantomSettingInfo> settingInfoList)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		PhantomManageConfig.Clear();
		foreach (PhantomSettingInfo settingInfo in settingInfoList)
		{
			PhantomSettingType settingType = settingInfo.SettingType;
			if (!PhantomManageConfig.TryGetValue(settingType, out List<PhantomManageConfigData> value))
			{
				value = new List<PhantomManageConfigData>();
				PhantomManageConfig[settingType] = value;
			}
			OnePhantomSetting setting = settingInfo.Setting;
			if (setting == null)
			{
				Log.Instance.Error((ELogModule)53, (ELogAuthor)44, "批量管理方案设置数据为空", default(ReadOnlySpan<(string, object)>));
				continue;
			}
			PhantomManageConfigData phantomManageConfigData = new PhantomManageConfigData(setting.Index);
			phantomManageConfigData.SetType(settingType);
			phantomManageConfigData.Parse(setting);
			value.Add(phantomManageConfigData);
			PhantomManageConfig[settingType] = value;
		}
		foreach (KeyValuePair<PhantomSettingType, List<PhantomManageConfigData>> item in PhantomManageConfig)
		{
			PhantomSettingType key = item.Key;
			List<PhantomManageConfigData> value2 = item.Value;
			while (value2.Count < GetConfigMaxCountConst())
			{
				PhantomManageConfigData phantomManageConfigData2 = new PhantomManageConfigData(value2.Count);
				phantomManageConfigData2.SetType(key);
				value2.Add(phantomManageConfigData2);
			}
		}
	}

	public void InitPhantomManageConfig(PhantomSettingResponse response)
	{
		PhantomManageConfig.Clear();
		InitSettingsByType((PhantomSettingType)0, new List<OnePhantomSetting>((IEnumerable<OnePhantomSetting>)response.AutoLockSettings));
		InitSettingsByType((PhantomSettingType)1, new List<OnePhantomSetting>((IEnumerable<OnePhantomSetting>)response.AutoDisuseSettings));
	}

	private OnePhantomSetting? GetSettingByIndex(int index, List<OnePhantomSetting> settingList)
	{
		foreach (OnePhantomSetting setting in settingList)
		{
			if (setting.Index == index)
			{
				return setting;
			}
		}
		return null;
	}

	private void InitSettingsByType(PhantomSettingType type, List<OnePhantomSetting> settings)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		List<PhantomManageConfigData> list = new List<PhantomManageConfigData>();
		int configMaxCountConst = GetConfigMaxCountConst();
		for (int i = 0; i < configMaxCountConst; i++)
		{
			PhantomManageConfigData phantomManageConfigData = new PhantomManageConfigData(i);
			phantomManageConfigData.SetType(type);
			OnePhantomSetting settingByIndex = GetSettingByIndex(i, settings);
			if (settingByIndex != null)
			{
				phantomManageConfigData.Parse(settingByIndex);
			}
			list.Add(phantomManageConfigData);
		}
		PhantomManageConfig[type] = list;
	}

	public List<InventoryDefine.IManageConfigTitleItemData> GetSettingTitleItemDataList()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int filterIdConst = GetFilterIdConst();
		Filter value = FilterConfig.Instance.GetFilterConfig(filterIdConst).Value;
		Span<int> ruleListBytes = value.GetRuleListBytes();
		List<InventoryDefine.IManageConfigTitleItemData> list = new List<InventoryDefine.IManageConfigTitleItemData>();
		Span<int> span = ruleListBytes;
		for (int i = 0; i < span.Length; i++)
		{
			int filterRuleId = span[i];
			InventoryDefine.ManageConfigTitleItemData manageConfigTitleItemData = new InventoryDefine.ManageConfigTitleItemData();
			manageConfigTitleItemData.FilterId = filterIdConst;
			manageConfigTitleItemData.FilterRuleId = filterRuleId;
			list.Add(manageConfigTitleItemData);
		}
		return list;
	}

	public int GetFilterIdConst()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomAutoLockFilterId").GetValueOrDefault();
	}

	public int GetConfigMaxCountConst()
	{
		return ConfigCommonParamById.GetIntConfig("PhantomSettingFilterMaxCount") ?? 10;
	}

	public InventoryDefine.ESettingGridType GetGridTypeByFilterRuleId(int filterRuleId)
	{
		InventoryDefine.ESettingGridType value = InventoryDefine.ESettingGridType.Small;
		InventoryDefine.recFilterRuleToGirdType.TryGetValue((FilterDefine.EFilterType)filterRuleId, out value);
		return value;
	}

	public void SetPhantomManageSelectSet(HashSet<int>? selectSet)
	{
		PhantomManageSelectSet = selectSet;
	}

	public HashSet<int>? GetPhantomManageSelectSet()
	{
		return PhantomManageSelectSet;
	}

	public void SetInventoryDataProxy(InventoryDataProxy proxy)
	{
		CurrentProxy = proxy;
	}

	public void ResetInventoryDataProxy()
	{
		_CurrentProxy = null;
	}

	public bool SupportInventoryViewShowCurrency()
	{
		return CurrentProxy.SupportShowCurrency();
	}

	public bool GetInteractiveItemsFunctionEnable()
	{
		return InteractiveItemsFunctionEnable;
	}

	public void SetInteractiveItemsFunctionEnable(bool enable)
	{
		bool flag = InteractiveItemsFunctionEnable != enable;
		InteractiveItemsFunctionEnable = enable;
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.OnInteractiveItemsFunctionEnableChanged, enable);
		}
	}

	public static InventoryModel GetOrCreateInstance()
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
		_Instance = new InventoryModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static InventoryModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
