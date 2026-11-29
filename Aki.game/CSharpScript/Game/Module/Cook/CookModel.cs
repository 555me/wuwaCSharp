using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.Module.Manufacture.Common;

namespace CSharpScript.Game.Module.Cook;

[Model(0)]
public class CookModel : ModelBase
{
	private double LimitRefreshTime;

	public int LastExp;

	public long? CurrentInteractCreatureDataLongId;

	private ECookDataType CookViewType;

	private ECookListType CookListType;

	private List<ICookingData>? CookingDataList;

	private readonly Dictionary<int, ECookDataTimeState> TimeoutCookingDataMap;

	private List<IMachiningData>? MachiningDataList;

	private int CookerLevel;

	private Dictionary<int, CookLevel>? CookLevelMap;

	private ICookerInfoData? CookerInfo;

	private List<ISingleItemInfo>? TmpMachiningSlotItemList;

	private List<ISingleItemInfo>? TmpEmptyMachiningSlotItemList;

	private Dictionary<int, int>? TmpEmptyMachiningSlotSelectedNumMap;

	private int? CookRoleId;

	private List<ICookRoleItemData>? CookRoleItemDataList;

	private int FixId;

	private long? EntityId;

	private List<ICookPopItem>? CookItemList;

	private static CookModel? _Instance;

	public ECookDataType CurrentCookViewType
	{
		get
		{
			return CookViewType;
		}
		set
		{
			CookViewType = value;
		}
	}

	public ECookListType CurrentCookListType
	{
		get
		{
			return CookListType;
		}
		set
		{
			CookListType = value;
		}
	}

	public int SelectedCookerLevel
	{
		get
		{
			return CookerLevel;
		}
		set
		{
			CookerLevel = value;
		}
	}

	public int? CurrentCookRoleId
	{
		get
		{
			return CookRoleId;
		}
		set
		{
			CookRoleId = value;
		}
	}

	public int CurrentFixId
	{
		get
		{
			return FixId;
		}
		set
		{
			FixId = value;
		}
	}

	public long? CurrentEntityId
	{
		get
		{
			return EntityId;
		}
		set
		{
			EntityId = value;
		}
	}

	public static CookModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		ClearCookRoleItemDataList();
		return true;
	}

	public CookModel()
	{
		LimitRefreshTime = -1.0;
		LastExp = 0;
		CookViewType = ECookDataType.CookMain;
		CookListType = ECookListType.Cooking;
		TimeoutCookingDataMap = new Dictionary<int, ECookDataTimeState>();
	}

	public void SaveLimitRefreshTime(long refreshTime)
	{
		LimitRefreshTime = (double)MathUtils.Instance.LongToNumber(refreshTime) * TimeUtil.Instance.Millisecond;
	}

	public bool CheckCanCook(int itemId)
	{
		if (CheckLimitCount(itemId) && CheckCoinEnough(itemId))
		{
			return CheckMaterialEnough(itemId);
		}
		return false;
	}

	public bool CheckLimitCount(int itemId)
	{
		ICookingData cookingDataById = GetCookingDataById(itemId);
		if (cookingDataById.LimitTotalCount > 0)
		{
			return cookingDataById.CookCount < cookingDataById.LimitTotalCount;
		}
		return true;
	}

	public bool CheckCoinEnough(int itemId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
		List<OneItemConfig> list = new List<OneItemConfig>();
		for (int i = 0; i < cookFormulaById.ConsumeItemsLength; i++)
		{
			list.Add(cookFormulaById.ConsumeItems(i).Value);
		}
		return InventoryModel.Instance.CheckIsCoinEnough(CookController.Instance.CookCoinId, list);
	}

	public bool CheckMaterialEnough(int itemId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
		for (int i = 0; i < cookFormulaById.ConsumeItemsLength; i++)
		{
			OneItemConfig value = cookFormulaById.ConsumeItems(i).Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(value.ItemId);
			if (value.Count > itemCountByConfigId)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckHasItemTimeoutStateChangedCore()
	{
		List<ICookingData> cookingDataList = CookingDataList;
		Dictionary<int, ECookDataTimeState> timeoutCookingDataMap = TimeoutCookingDataMap;
		foreach (int item in new List<int>(timeoutCookingDataMap.Keys))
		{
			timeoutCookingDataMap[item]--;
		}
		bool result = false;
		foreach (ICookingData item2 in cookingDataList)
		{
			if (item2.ExistStartTime != 0.0 && item2.ExistEndTime != 0.0)
			{
				int itemId = item2.ItemId;
				ECookDataTimeState eCookDataTimeState = (TimeUtil.Instance.IsInTimeSpan(item2.ExistStartTime, item2.ExistEndTime) ? ECookDataTimeState.IN : ECookDataTimeState.OUT);
				if (!timeoutCookingDataMap.TryGetValue(itemId, out var value) || value != eCookDataTimeState - 1)
				{
					result = true;
				}
				timeoutCookingDataMap[itemId] = eCookDataTimeState;
			}
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ECookDataTimeState> item3 in timeoutCookingDataMap)
		{
			if (item3.Value == ECookDataTimeState.IN2NIL || item3.Value == ECookDataTimeState.OUT2NIL)
			{
				list.Add(item3.Key);
			}
		}
		foreach (int item4 in list)
		{
			timeoutCookingDataMap.Remove(item4);
		}
		return result;
	}

	public void CreateCookingDataList(IReadOnlyList<SingleFoodFormulaInfo> cookFoodDataList)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		//IL_017c: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d5: Unknown result type (might be due to invalid IL or missing references)
		if (CookingDataList == null)
		{
			CookingDataList = new List<ICookingData>();
		}
		CookingDataList.Clear();
		IReadOnlyList<CookFormula> readOnlyList = CookConfig.Instance.GetCookFormula() ?? new List<CookFormula>();
		Dictionary<int, ICookingData> dictionary = new Dictionary<int, ICookingData>();
		ItemInfo value;
		if (readOnlyList != null)
		{
			foreach (CookFormula item in readOnlyList)
			{
				CookFormula current = item;
				Nullable config = ItemConfig.Instance.GetConfig(current.FoodItemId);
				CookingData cookingData = new CookingData
				{
					MainType = ECookListType.Cooking,
					SubType = ESubCookDataType.CookMenu,
					UniqueId = 0,
					ItemId = current.Id,
					CookCount = 0,
					IsNew = false,
					LastRoleId = null,
					IsCook = 0
				};
				value = config.Value;
				cookingData.Quality = value.QualityId;
				cookingData.EffectType = current.TypeId;
				cookingData.DataId = current.FoodItemId;
				cookingData.LimitTotalCount = 0;
				cookingData.LimitedCount = 0;
				cookingData.ExistStartTime = 0.0;
				cookingData.ExistEndTime = 0.0;
				cookingData.IsUnLock = false;
				CookingData cookingData2 = cookingData;
				dictionary.Add(cookingData2.ItemId, cookingData2);
				CookingDataList.Add(cookingData2);
			}
		}
		ICookingData cookingData3 = null;
		if (cookFoodDataList == null)
		{
			return;
		}
		foreach (SingleFoodFormulaInfo cookFoodData in cookFoodDataList)
		{
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(cookFoodData.Id);
			Nullable config2 = ItemConfig.Instance.GetConfig(cookFormulaById.FoodItemId);
			if (dictionary.ContainsKey(cookFoodData.Id))
			{
				cookingData3 = dictionary[cookFoodData.Id];
				cookingData3.CookCount = cookFoodData.CookCount;
				cookingData3.IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CookerLevelKey, cookFoodData.Id);
				cookingData3.LastRoleId = cookFoodData.LastRoleId;
				cookingData3.IsCook = 0;
				cookingData3.LimitTotalCount = cookFoodData.LimitCount;
				cookingData3.LimitedCount = cookFoodData.LimitCookCount;
				cookingData3.DataId = cookFormulaById.FoodItemId;
				cookingData3.ExistStartTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
				cookingData3.ExistEndTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				cookingData3.IsUnLock = true;
			}
			else
			{
				CookingData cookingData4 = new CookingData
				{
					MainType = ECookListType.Cooking,
					SubType = ESubCookDataType.CookFood,
					UniqueId = 0,
					ItemId = cookFoodData.Id,
					CookCount = cookFoodData.CookCount,
					IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CookerLevelKey, cookFoodData.Id),
					LastRoleId = cookFoodData.LastRoleId,
					IsCook = 0
				};
				value = config2.Value;
				cookingData4.Quality = value.QualityId;
				cookingData4.EffectType = cookFormulaById.TypeId;
				cookingData4.DataId = cookFormulaById.FoodItemId;
				cookingData4.LimitTotalCount = cookFoodData.LimitCount;
				cookingData4.LimitedCount = cookFoodData.LimitCookCount;
				cookingData4.ExistStartTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
				cookingData4.ExistEndTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				cookingData4.IsUnLock = true;
				cookingData3 = cookingData4;
				CookingDataList.Add(cookingData3);
			}
			cookingData3.IsCook = (CheckCanCook(cookFoodData.Id) ? 1 : 0);
		}
	}

	public void UpdateCookingDataList(IReadOnlyList<SingleFoodFormulaInfo> cookFoodDataList)
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		if (CookingDataList == null)
		{
			CreateCookingDataList(cookFoodDataList);
		}
		if (cookFoodDataList == null)
		{
			return;
		}
		foreach (SingleFoodFormulaInfo cookFoodData in cookFoodDataList)
		{
			foreach (ICookingData cookingData in CookingDataList)
			{
				if (cookFoodData.Id == cookingData.ItemId)
				{
					cookingData.CookCount = cookFoodData.CookCount;
					cookingData.LimitTotalCount = cookFoodData.LimitCount;
					cookingData.LimitedCount = cookFoodData.LimitCookCount;
					if (!cookingData.IsUnLock)
					{
						CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(cookFoodData.Id);
						cookingData.IsNew = true;
						cookingData.IsUnLock = true;
						cookingData.DataId = cookFormulaById.FoodItemId;
						cookingData.ExistStartTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
						cookingData.ExistEndTime = (double)MathUtils.Instance.LongToNumber(cookFoodData.LimitEndTime) * TimeUtil.Instance.Millisecond;
						NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.CookerLevelKey, cookFoodData.Id);
						GenericPromptController.Instance.ShowPromptByCode("FormulaLearned");
					}
					cookingData.IsCook = (CheckCanCook(cookFoodData.Id) ? 1 : 0);
				}
			}
		}
	}

	public void UpdateCookingDataByServerConfig(IReadOnlyList<OneFormulaConfig> formulaConfigs)
	{
		if (formulaConfigs == null)
		{
			return;
		}
		foreach (OneFormulaConfig formulaCfg in formulaConfigs)
		{
			double existStartTime = (double)MathUtils.Instance.LongToNumber(formulaCfg.LimitBeginTime) * TimeUtil.Instance.Millisecond;
			double existEndTime = (double)MathUtils.Instance.LongToNumber(formulaCfg.LimitEndTime) * TimeUtil.Instance.Millisecond;
			int num = CookingDataList.FindIndex((ICookingData v) => v.ItemId == formulaCfg.Id);
			if (num != -1)
			{
				CookingDataList[num].ExistStartTime = existStartTime;
				CookingDataList[num].ExistEndTime = existEndTime;
			}
		}
	}

	public void UnlockCookMenuData(int formulaId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(formulaId);
		int i;
		for (i = 0; i < CookingDataList.Count && (CookingDataList[i].SubType != ESubCookDataType.CookMenu || CookingDataList[i].ItemId != cookFormulaById.FormulaItemId); i++)
		{
		}
		CookingDataList.RemoveAt(i);
	}

	public List<ICookingData> GetCookingDataList()
	{
		return CookingDataList.FindAll((ICookingData data) => !LinkedItemConfig.Instance.ShouldHide(data.ItemId, data.IsUnLock));
	}

	public ICookingData? GetCookingDataById(int itemId)
	{
		foreach (ICookingData cookingData in CookingDataList)
		{
			if (itemId == cookingData.ItemId)
			{
				return cookingData;
			}
		}
		return null;
	}

	public int GetCookRoleId(int itemId)
	{
		ICookingData cookingDataById = GetCookingDataById(itemId);
		if (cookingDataById != null && cookingDataById.LastRoleId.HasValue && cookingDataById.LastRoleId != 0)
		{
			return cookingDataById.LastRoleId.Value;
		}
		if (PlayerInfoModel.Instance.GetPlayerRoleId() != 0)
		{
			return PlayerInfoModel.Instance.GetPlayerRoleId();
		}
		return 1502;
	}

	public void CreateMachiningDataList()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		if (MachiningDataList == null)
		{
			MachiningDataList = new List<IMachiningData>();
		}
		foreach (CookProcessed item2 in CookConfig.Instance.GetCookProcessed())
		{
			CookProcessed current = item2;
			Nullable config = ItemConfig.Instance.GetConfig(current.FinalItemId);
			MachiningData machiningData = new MachiningData
			{
				MainType = ECookListType.Machining,
				ItemId = current.Id,
				IsUnLock = false,
				InteractiveList = new List<int>(),
				UnlockList = new List<int>(),
				IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.CookerLevelKey, current.Id),
				IsMachining = (CookController.Instance.CheckCanProcessed(current.Id) ? 1 : 0)
			};
			ItemInfo value = config.Value;
			machiningData.Quality = value.QualityId;
			MachiningData item = machiningData;
			MachiningDataList.Add(item);
		}
		MachiningDataList.Sort(SortMachiningData);
	}

	private int SortMachiningData(IMachiningData aMachiningData, IMachiningData bMachiningData)
	{
		int isUnLock = (aMachiningData.IsUnLock ? 1 : 0);
		int isUnLock2 = (bMachiningData.IsUnLock ? 1 : 0);
		if (isUnLock == 1 && isUnLock == isUnLock2)
		{
			if (aMachiningData.IsMachining == bMachiningData.IsMachining)
			{
				if (aMachiningData.Quality == bMachiningData.Quality)
				{
					return aMachiningData.ItemId - bMachiningData.ItemId;
				}
				return aMachiningData.Quality - bMachiningData.Quality;
			}
			return bMachiningData.IsMachining - aMachiningData.IsMachining;
		}
		if (isUnLock == 0 && isUnLock == isUnLock2)
		{
			if (aMachiningData.Quality == bMachiningData.Quality)
			{
				return aMachiningData.ItemId - bMachiningData.ItemId;
			}
			return aMachiningData.Quality - bMachiningData.Quality;
		}
		return isUnLock2 - isUnLock;
	}

	public void UpdateMachiningDataList(IReadOnlyList<SingleProcessedFoodFormulaInfo> machiningDataList, bool isNew)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		//IL_0165: Unknown result type (might be due to invalid IL or missing references)
		if (machiningDataList != null)
		{
			foreach (SingleProcessedFoodFormulaInfo machiningData in machiningDataList)
			{
				foreach (IMachiningData machiningData2 in MachiningDataList)
				{
					if (machiningData.Id != machiningData2.ItemId)
					{
						continue;
					}
					List<int> list = new List<int>();
					List<int> list2 = new List<int>();
					CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(machiningData.Id);
					if (machiningData.LockState)
					{
						for (int i = 0; i < cookProcessedById.ConsumeItemsIdLength; i++)
						{
							OneItemConfig value = cookProcessedById.ConsumeItemsId(i).Value;
							list2.Add(value.ItemId);
						}
						for (int j = 0; j < cookProcessedById.InterationIdLength; j++)
						{
							list.Add(cookProcessedById.InterationId(j));
						}
					}
					else
					{
						if (machiningData.Interations != null)
						{
							foreach (int interation in machiningData.Interations)
							{
								list.Add(interation);
							}
						}
						foreach (int item in list)
						{
							int num = -1;
							for (int k = 0; k < cookProcessedById.InterationIdLength; k++)
							{
								if (cookProcessedById.InterationId(k) == item)
								{
									num = k;
									break;
								}
							}
							if (num >= 0)
							{
								OneItemConfig value2 = cookProcessedById.ConsumeItemsId(num).Value;
								int itemId = value2.ItemId;
								list2.Add(itemId);
							}
						}
					}
					machiningData2.IsUnLock = list.Count == cookProcessedById.InterationIdLength;
					machiningData2.InteractiveList = list;
					machiningData2.UnlockList = list2;
					machiningData2.IsMachining = (CookController.Instance.CheckCanProcessed(machiningData.Id) ? 1 : 0);
					if (isNew)
					{
						machiningData2.IsNew = isNew;
						NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.CookerLevelKey, machiningData.Id);
						if (machiningData.LockState)
						{
							GenericPromptController.Instance.ShowPromptByCode("FormulaLearned");
						}
					}
					break;
				}
			}
		}
		MachiningDataList.Sort(SortMachiningData);
	}

	public List<IMachiningData> GetMachiningDataList()
	{
		return MachiningDataList;
	}

	public IMachiningData? GetMachiningDataById(int id)
	{
		foreach (IMachiningData machiningData in MachiningDataList)
		{
			if (id == machiningData.ItemId)
			{
				return machiningData;
			}
		}
		return null;
	}

	public void CreateCookerInfo(CookingInfo cookerInfo)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UpdateCookerInfo(cookerInfo);
		CookLevelMap = new Dictionary<int, CookLevel>();
		foreach (CookLevel item in CookConfig.Instance.GetCookLevel())
		{
			CookLevel current = item;
			CookLevelMap.Add(current.Id, current);
		}
	}

	public void UpdateCookerInfo(CookingInfo cookerInfo)
	{
		int addExp = 0;
		if (CookerInfo != null)
		{
			LastExp = CookerInfo.TotalProficiencys;
			addExp = cookerInfo.TotalProficiencys - CookerInfo.TotalProficiencys;
		}
		CookerInfo = new CookerInfoData
		{
			CookingLevel = cookerInfo.CookingLevel,
			TotalProficiencys = cookerInfo.TotalProficiencys,
			AddExp = addExp
		};
	}

	public ICookerInfoData GetCookerInfo()
	{
		return CookerInfo;
	}

	public void CleanAddExp()
	{
		CookerInfo.AddExp = 0;
	}

	public CookLevel GetCookLevelByLevel(int level)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return CookLevelMap[level];
	}

	public int GetCookerMaxLevel()
	{
		return CookLevelMap.Count;
	}

	public int GetSumExpByLevel(int level)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int cookerMaxLevel = GetCookerMaxLevel();
		int num = level + 1;
		if (num > cookerMaxLevel)
		{
			num = cookerMaxLevel;
		}
		CookLevel cookLevelByLevel = GetCookLevelByLevel(num);
		return cookLevelByLevel.Completeness;
	}

	public int GetDropIdByLevel(int level)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		int cookerMaxLevel = GetCookerMaxLevel();
		int num = level + 1;
		if (num > cookerMaxLevel)
		{
			return -1;
		}
		CookLevel cookLevelByLevel = GetCookLevelByLevel(num);
		return cookLevelByLevel.DropIds;
	}

	public void CreateTmpMachiningItemList(List<ISingleItemInfo> itemInfoList)
	{
		if (TmpMachiningSlotItemList == null)
		{
			TmpMachiningSlotItemList = new List<ISingleItemInfo>();
		}
		TmpMachiningSlotItemList.Clear();
		if (TmpEmptyMachiningSlotItemList == null)
		{
			TmpEmptyMachiningSlotItemList = new List<ISingleItemInfo>();
		}
		TmpEmptyMachiningSlotItemList.Clear();
		if (TmpEmptyMachiningSlotSelectedNumMap == null)
		{
			TmpEmptyMachiningSlotSelectedNumMap = new Dictionary<int, int>();
		}
		TmpEmptyMachiningSlotSelectedNumMap.Clear();
		TmpMachiningSlotItemList.Clear();
		TmpEmptyMachiningSlotItemList.Clear();
		foreach (ISingleItemInfo itemInfo in itemInfoList)
		{
			TmpMachiningSlotItemList.Add(itemInfo);
			if (!itemInfo.Proto_IsUnlock)
			{
				TmpEmptyMachiningSlotItemList.Add(itemInfo);
			}
		}
	}

	public void UpdateTmpMachiningItemList(int index, ISingleItemInfo itemInfo)
	{
		TmpMachiningSlotItemList[index] = itemInfo;
	}

	public void SubOneTmpMachiningItemSelectNum(int index)
	{
		if (TmpMachiningSlotItemList[index] == null)
		{
			return;
		}
		ISingleItemInfo singleItemInfo = TmpMachiningSlotItemList[index];
		if (!TmpEmptyMachiningSlotSelectedNumMap.ContainsKey(singleItemInfo.Proto_ItemId))
		{
			return;
		}
		int num = TmpEmptyMachiningSlotSelectedNumMap[singleItemInfo.Proto_ItemId] - 1;
		TmpEmptyMachiningSlotSelectedNumMap[singleItemInfo.Proto_ItemId] = num;
		if (num <= 0)
		{
			TmpEmptyMachiningSlotSelectedNumMap.Remove(singleItemInfo.Proto_ItemId);
			singleItemInfo.Proto_IsUnlock = false;
			ISingleItemInfo singleItemInfo2 = new ISingleItemInfo
			{
				Proto_IsUnlock = false,
				Proto_ItemId = 0,
				Proto_ItemNum = 0
			};
			singleItemInfo2.Proto_IsUnlock = singleItemInfo.Proto_IsUnlock;
			singleItemInfo2.Proto_ItemId = singleItemInfo.Proto_ItemId;
			int i;
			for (i = TmpEmptyMachiningSlotItemList.IndexOf(singleItemInfo); i < TmpEmptyMachiningSlotItemList.Count - 1; i++)
			{
				ISingleItemInfo singleItemInfo3 = TmpEmptyMachiningSlotItemList[i + 1];
				ISingleItemInfo singleItemInfo4 = TmpEmptyMachiningSlotItemList[i];
				singleItemInfo4.Proto_IsUnlock = singleItemInfo3.Proto_IsUnlock;
				singleItemInfo4.Proto_ItemId = singleItemInfo3.Proto_ItemId;
			}
			TmpEmptyMachiningSlotItemList[i].Proto_IsUnlock = singleItemInfo2.Proto_IsUnlock;
			TmpEmptyMachiningSlotItemList[i].Proto_ItemId = singleItemInfo2.Proto_ItemId;
		}
	}

	public void ClearTmpMachiningItemList()
	{
		TmpMachiningSlotItemList.Clear();
		TmpEmptyMachiningSlotItemList.Clear();
		TmpEmptyMachiningSlotSelectedNumMap.Clear();
	}

	public void SetEmptyBySelectedItem(int index, bool isUnlock, int? selectedItemId = null, int? selectedCount = null)
	{
		ISingleItemInfo singleItemInfo = TmpEmptyMachiningSlotItemList[index];
		if (singleItemInfo == null)
		{
			return;
		}
		if (selectedItemId.HasValue)
		{
			singleItemInfo.Proto_ItemId = selectedItemId.Value;
			if (selectedCount.HasValue)
			{
				TmpEmptyMachiningSlotSelectedNumMap[selectedItemId.Value] = selectedCount.Value;
			}
		}
		singleItemInfo.Proto_IsUnlock = isUnlock;
	}

	public (bool, int) IsSelectNumFromEmpty(int itemId)
	{
		bool item = false;
		int item2 = 0;
		if (TmpEmptyMachiningSlotSelectedNumMap.ContainsKey(itemId))
		{
			item = true;
			item2 = TmpEmptyMachiningSlotSelectedNumMap[itemId];
		}
		return (item, item2);
	}

	public bool CheckCanProcessedNew(int itemId)
	{
		if (TmpEmptyMachiningSlotSelectedNumMap.Count == 0)
		{
			return CookController.Instance.CheckCanProcessed(itemId);
		}
		bool result = true;
		foreach (ISingleItemInfo tmpMachiningSlotItem in TmpMachiningSlotItemList)
		{
			if (TmpEmptyMachiningSlotSelectedNumMap.ContainsKey(tmpMachiningSlotItem.Proto_ItemId))
			{
				int num = TmpEmptyMachiningSlotSelectedNumMap[tmpMachiningSlotItem.Proto_ItemId];
				if (tmpMachiningSlotItem.Proto_ItemNum > num)
				{
					result = false;
					break;
				}
			}
		}
		return result;
	}

	public List<ISingleItemInfo> GetTmpMachiningItemList()
	{
		return TmpMachiningSlotItemList;
	}

	public int GetEmptyMachiningItemListNum()
	{
		return TmpEmptyMachiningSlotItemList.Count;
	}

	public void UpdateCookRoleItemDataList()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (CookRoleItemDataList == null)
		{
			CookRoleItemDataList = new List<ICookRoleItemData>();
		}
		CookRoleItemDataList.Clear();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			List<ICookRoleItemData>? cookRoleItemDataList = CookRoleItemDataList;
			CookRoleItemData cookRoleItemData = new CookRoleItemData
			{
				RoleId = roleInstance.GetRoleId(),
				RoleName = roleInstance.GetRoleRealName()
			};
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			cookRoleItemData.RoleIcon = roleConfig.RoleHeadIcon;
			cookRoleItemData.IsBuff = false;
			cookRoleItemData.ItemId = 0;
			cookRoleItemDataList.Add(cookRoleItemData);
		}
	}

	public void ClearCookRoleItemDataList()
	{
		CookRoleItemDataList = null;
	}

	public List<ICookRoleItemData> GetCookRoleItemDataList(int itemId)
	{
		if (CookRoleItemDataList == null)
		{
			UpdateCookRoleItemDataList();
		}
		foreach (ICookRoleItemData cookRoleItemData in CookRoleItemDataList)
		{
			cookRoleItemData.ItemId = itemId;
			cookRoleItemData.IsBuff = CookController.Instance.CheckIsBuff(cookRoleItemData.RoleId, itemId);
		}
		CookRoleItemDataList.Sort(SortCookRoleItemDataList);
		return CookRoleItemDataList;
	}

	private int SortCookRoleItemDataList(ICookRoleItemData dataA, ICookRoleItemData dataB)
	{
		if (dataA.IsBuff == dataB.IsBuff)
		{
			return dataA.RoleId - dataB.RoleId;
		}
		if (dataA.IsBuff)
		{
			return -1;
		}
		return 1;
	}

	public List<ISingleItemInfo> GetCookMaterialList(int itemId, ECookListType type)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		if (type == ECookListType.Cooking)
		{
			CookFormula cookFormulaById = CookConfig.Instance.GetCookFormulaById(itemId);
			for (int i = 0; i < cookFormulaById.ConsumeItemsLength; i++)
			{
				OneItemConfig value = cookFormulaById.ConsumeItems(i).Value;
				list.Add(new ISingleItemInfo
				{
					Proto_ItemId = value.ItemId,
					Proto_ItemNum = value.Count,
					Proto_IsUnlock = true
				});
			}
		}
		else
		{
			IMachiningData machiningDataById = GetMachiningDataById(itemId);
			CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
			for (int j = 0; j < cookProcessedById.ConsumeItemsIdLength; j++)
			{
				OneItemConfig value2 = cookProcessedById.ConsumeItemsId(j).Value;
				list.Add(new ISingleItemInfo
				{
					Proto_ItemId = value2.ItemId,
					Proto_ItemNum = value2.Count,
					Proto_IsUnlock = machiningDataById.UnlockList.Contains(value2.ItemId)
				});
			}
		}
		return list;
	}

	public List<ISingleItemInfo> GetMachiningMaterialStudyList(int itemId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		IMachiningData machiningDataById = GetMachiningDataById(itemId);
		CookProcessed cookProcessedById = CookConfig.Instance.GetCookProcessedById(itemId);
		for (int i = 0; i < cookProcessedById.ConsumeItemsIdLength; i++)
		{
			OneItemConfig value = cookProcessedById.ConsumeItemsId(i).Value;
			bool flag = machiningDataById.UnlockList.Contains(value.ItemId);
			list.Add(new ISingleItemInfo
			{
				Proto_ItemId = (flag ? value.ItemId : 0),
				Proto_ItemNum = value.Count,
				Proto_IsUnlock = flag
			});
		}
		return list;
	}

	public string? GetRefreshLimitTime()
	{
		if (LimitRefreshTime == 0.0)
		{
			return null;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return TimeUtil.Instance.GetRemainTimeDataFormat(LimitRefreshTime - serverTime).CountDownText;
	}

	public double GetRefreshLimitTimeValue()
	{
		if (LimitRefreshTime <= 0.0)
		{
			return 1.0;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		return TimeUtil.Instance.GetRemainTimeDataFormat(LimitRefreshTime - serverTime).RemainingTime;
	}

	public void UpdateCookItemList(IReadOnlyList<SingleItemInfo> itemList)
	{
		if (CookItemList == null)
		{
			CookItemList = new List<ICookPopItem>();
		}
		CookItemList.Clear();
		if (itemList == null)
		{
			return;
		}
		foreach (SingleItemInfo item in itemList)
		{
			CookItemList.Add(new CookPopItem
			{
				ItemId = item.ItemId,
				ItemNum = item.ItemNum
			});
		}
	}

	public List<ICookPopItem>? GetCookItemList()
	{
		return CookItemList;
	}

	public static CookModel GetOrCreateInstance()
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
		_Instance = new CookModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CookModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
