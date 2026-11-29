using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.Manufacture.Common;

namespace CSharpScript.Game.Module.Manufacture.Forging;

public class ForgingModel : ModelBase
{
	private double LimitRefreshTime = -1.0;

	public long? CurrentInteractCreatureDataLongId;

	private EForgingViewType ForgingViewType;

	public PlayFlow? ForgingEnterFlow;

	public PlayFlow? ForgingSuccessFlow;

	public PlayFlow? ForgingFailFlow;

	private List<IWeaponForgingData>? ForgingDataList;

	private readonly Dictionary<int, IWeaponForgingData> ForgingDataMap = new Dictionary<int, IWeaponForgingData>();

	private List<ICommonPopItemData>? ForgingItemList;

	private int ForgingRoleId;

	private List<ICommonRoleItemData>? ForgingRoleItemDataList;

	private static ForgingModel? _Instance;

	public EForgingViewType CurrentForgingViewType
	{
		get
		{
			return ForgingViewType;
		}
		set
		{
			ForgingViewType = value;
		}
	}

	public int CurrentForgingRoleId
	{
		get
		{
			return ForgingRoleId;
		}
		set
		{
			ForgingRoleId = value;
		}
	}

	public static ForgingModel Instance => _Instance;

	public void SaveLimitRefreshTime(long refreshTime)
	{
		LimitRefreshTime = (double)refreshTime * TimeUtil.Instance.Millisecond;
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

	protected override bool OnInit()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Expected Obj, but got Unknown
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Expected Obj, but got Unknown
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Expected Obj, but got Unknown
		ForgingEnterFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ForgingEnterStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ForgingEnterFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ForgingEnterFlowId").Value
		};
		ForgingSuccessFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ForgingSuccessStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ForgingSuccessFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ForgingSuccessFlowId").Value
		};
		ForgingFailFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ForgingFailStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ForgingFailFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ForgingFailFlowId").Value
		};
		return true;
	}

	protected override bool OnClear()
	{
		ForgingEnterFlow = null;
		ForgingSuccessFlow = null;
		ForgingFailFlow = null;
		return true;
	}

	public void CreateForgingDataList()
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0122: Unknown result type (might be due to invalid IL or missing references)
		if (ForgingDataList == null)
		{
			ForgingDataList = new List<IWeaponForgingData>();
		}
		ForgingDataList.Clear();
		foreach (ForgeFormula forge in ForgingConfig.Instance.GetForgeList())
		{
			ForgeFormula current = forge;
			int id = current.Id;
			Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(id);
			WeaponConfig instance = WeaponConfig.Instance;
			ForgeFormula value = forgeFormulaById.Value;
			Nullable weaponConfigByItemId = instance.GetWeaponConfigByItemId(value.ItemId);
			IWeaponForgingData weaponForgingData = new IWeaponForgingData
			{
				MainType = EForgingListType.WeaponForging,
				ItemId = id,
				IsUnlock = 0
			};
			value = forgeFormulaById.Value;
			weaponForgingData.FormulaItemId = value.FormulaItemId;
			weaponForgingData.UniqueId = 0;
			weaponForgingData.IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ForgingLevelKey, id);
			weaponForgingData.IsForging = 0;
			WeaponConf value2 = weaponConfigByItemId.Value;
			weaponForgingData.Quality = value2.QualityId;
			weaponForgingData.LastRoleId = 0;
			value2 = weaponConfigByItemId.Value;
			weaponForgingData.WeaponType = value2.WeaponType;
			weaponForgingData.ExistStartTime = 0.0;
			weaponForgingData.ExistEndTime = 0.0;
			weaponForgingData.MadeCountInLimitTime = 0;
			weaponForgingData.TotalMakeCountInLimitTime = 0;
			value = forgeFormulaById.Value;
			weaponForgingData.SortId = value.SortId;
			IWeaponForgingData weaponForgingData2 = weaponForgingData;
			ForgingDataList.Add(weaponForgingData2);
			ForgingDataMap[id] = weaponForgingData2;
			weaponForgingData2.IsForging = (CheckCanForging(id) ? 1 : 0);
		}
	}

	private void RemoveForgingDataByItemId(int itemId)
	{
		int index = ForgingDataList.FindIndex((IWeaponForgingData v) => v.ItemId == itemId);
		ForgingDataList.RemoveAt(index);
		ForgingDataMap.Remove(itemId);
	}

	public bool CheckCanForging(int id)
	{
		IWeaponForgingData forgingDataById = GetForgingDataById(id);
		if (CheckUnlock(forgingDataById) && CheckLimitCount(forgingDataById) && CheckCoinEnough(forgingDataById.ItemId))
		{
			return CheckMaterialEnough(forgingDataById.ItemId);
		}
		return false;
	}

	public bool CheckCoinEnough(int id)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable forgeFormulaById = ForgingConfig.Instance.GetForgeFormulaById(id);
		InventoryModel instance = InventoryModel.Instance;
		int forgingCostId = ForgingController.Instance.ForgingCostId;
		ForgeFormula value = forgeFormulaById.Value;
		return instance.CheckIsCoinEnough(forgingCostId, value.ConsumeItems());
	}

	public bool CheckLimitCount(IWeaponForgingData data)
	{
		if (data.TotalMakeCountInLimitTime > 0)
		{
			return data.MadeCountInLimitTime < data.TotalMakeCountInLimitTime;
		}
		return true;
	}

	public bool CheckUnlock(IWeaponForgingData data)
	{
		return data.IsUnlock > 0;
	}

	public bool CheckMaterialEnough(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(id).Value;
		OneItemConfig[] array = value.ConsumeItems();
		for (int i = 0; i < array.Length; i++)
		{
			OneItemConfig val = array[i];
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(val.ItemId);
			if (val.Count > itemCountByConfigId)
			{
				return false;
			}
		}
		return true;
	}

	public void UpdateForgingDataList(IList<OneForgeInfo> forgingDataList)
	{
		foreach (OneForgeInfo forgingData in forgingDataList)
		{
			int id = forgingData.Id;
			IWeaponForgingData forgingDataById = GetForgingDataById(id);
			if (forgingDataById != null)
			{
				forgingDataById.LastRoleId = forgingData.LastRoleId;
				forgingDataById.ExistStartTime = (double)forgingData.LimitBeginTime * TimeUtil.Instance.Millisecond;
				forgingDataById.ExistEndTime = (double)MathUtils.Instance.LongToNumber(forgingData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				forgingDataById.MadeCountInLimitTime = forgingData.LimitForgeCount;
				forgingDataById.TotalMakeCountInLimitTime = forgingData.LimitCount;
				forgingDataById.IsUnlock = 1;
				forgingDataById.IsForging = (CheckCanForging(id) ? 1 : 0);
			}
		}
	}

	public void UpdateForgingByServerConfig(IList<OneForgeInfo> forgeConfigs)
	{
		foreach (OneForgeInfo forgeConfig in forgeConfigs)
		{
			double num = (double)forgeConfig.LimitBeginTime * TimeUtil.Instance.Millisecond;
			double num2 = (double)forgeConfig.LimitEndTime * TimeUtil.Instance.Millisecond;
			int id = forgeConfig.Id;
			IWeaponForgingData forgingDataById = GetForgingDataById(id);
			if (forgingDataById != null)
			{
				if ((num == 0.0 && num2 == 0.0) || TimeUtil.Instance.IsInTimeSpan(num, num2))
				{
					forgingDataById.ExistStartTime = num;
					forgingDataById.ExistEndTime = num2;
				}
				else
				{
					RemoveForgingDataByItemId(id);
				}
			}
		}
	}

	public List<IWeaponForgingData>? GetForgingDataList()
	{
		return ForgingDataList;
	}

	public IWeaponForgingData? GetForgingDataById(int id)
	{
		if (!ForgingDataMap.TryGetValue(id, out IWeaponForgingData value))
		{
			return null;
		}
		return value;
	}

	public int GetForgingRoleId(int itemId)
	{
		IWeaponForgingData forgingDataById = GetForgingDataById(itemId);
		if (forgingDataById != null && forgingDataById.LastRoleId > 0)
		{
			return forgingDataById.LastRoleId;
		}
		return PlayerInfoModel.Instance.GetPlayerRoleId();
	}

	public List<ISingleItemInfo> GetForgingMaterialList(int itemId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		ForgeFormula value = ForgingConfig.Instance.GetForgeFormulaById(itemId).Value;
		OneItemConfig[] array = value.ConsumeItems();
		for (int i = 0; i < array.Length; i++)
		{
			OneItemConfig val = array[i];
			list.Add(new ISingleItemInfo
			{
				Proto_ItemId = val.ItemId,
				Proto_ItemNum = val.Count,
				Proto_IsUnlock = true
			});
		}
		return list;
	}

	public void UpdateForgingItemList(IList<SingleItemInfo> itemList)
	{
		if (ForgingItemList == null)
		{
			ForgingItemList = new List<ICommonPopItemData>();
		}
		ForgingItemList.Clear();
		foreach (SingleItemInfo item in itemList)
		{
			ForgingItemList.Add(new ICommonPopItemData
			{
				ItemId = item.ItemId,
				ItemNum = item.ItemNum
			});
		}
	}

	public List<ICommonPopItemData>? GetForgingItemList()
	{
		return ForgingItemList;
	}

	public void UpdateHelpRoleItemDataList()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (ForgingRoleItemDataList == null)
		{
			ForgingRoleItemDataList = new List<ICommonRoleItemData>();
		}
		ForgingRoleItemDataList.Clear();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			List<ICommonRoleItemData>? forgingRoleItemDataList = ForgingRoleItemDataList;
			ICommonRoleItemData commonRoleItemData = new ICommonRoleItemData
			{
				RoleId = roleInstance.GetRoleId(),
				RoleName = roleInstance.GetRoleRealName()
			};
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			commonRoleItemData.RoleIcon = roleConfig.RoleHeadIcon;
			commonRoleItemData.IsBuff = false;
			commonRoleItemData.ItemId = 0;
			forgingRoleItemDataList.Add(commonRoleItemData);
		}
	}

	public List<ICommonRoleItemData> GetHelpRoleItemDataList(int itemId)
	{
		if (ForgingRoleItemDataList == null)
		{
			UpdateHelpRoleItemDataList();
		}
		foreach (ICommonRoleItemData forgingRoleItemData in ForgingRoleItemDataList)
		{
			forgingRoleItemData.ItemId = itemId;
			forgingRoleItemData.IsBuff = ForgingController.Instance.CheckIsBuff(forgingRoleItemData.RoleId, itemId);
		}
		ForgingRoleItemDataList.Sort(SortHelpRoleItemDataList);
		return ForgingRoleItemDataList;
	}

	private int SortHelpRoleItemDataList(ICommonRoleItemData dataA, ICommonRoleItemData dataB)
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

	public static ForgingModel GetOrCreateInstance()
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
		_Instance = new ForgingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ForgingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
