using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.Manufacture.Compose;

public class ComposeModel : ModelBase
{
	public Dictionary<int, List<int>> ExchangeItemBaseMap = new Dictionary<int, List<int>>();

	private double LimitRefreshTime = -1.0;

	public long? CurrentInteractCreatureDataLongId;

	public int CurrentExchangeConsume;

	private EComposeViewType ComposeViewType;

	public int LastExp;

	public PlayFlow? ComposeEnterFlow;

	public PlayFlow? ComposeSuccessFlow;

	public PlayFlow? ComposeFailFlow;

	private EComposeListType ComposeListType = EComposeListType.Purification;

	private List<IReagentProductionData> ReagentProductionDataList = new List<IReagentProductionData>();

	private List<IExchangeData> ExchangeDataList = new List<IExchangeData>();

	private List<IStructureData>? StructureDataList;

	private List<IPurificationData>? PurificationDataList;

	public List<SingleItemInfo>? PurificationComposeMaterialList;

	private List<ICollectData>? CollectDataList;

	public List<SingleItemInfo>? CollectComposeMaterialList;

	private int ComposeLevel;

	private Dictionary<int, SynthesisLevel>? ComposeLevelMap;

	private IComposeLevelInfoData? ComposeLevelInfo;

	private List<ICommonPopItemData>? ComposeItemList;

	private int ComposeRoleId;

	private List<ICommonRoleItemData>? ComposeRoleItemDataList;

	public ISelectedData? ComposeSelectItem;

	public EUiViewName? ComposeSkipSourceView;

	private static ComposeModel? _Instance;

	public EComposeViewType CurrentComposeViewType
	{
		get
		{
			return ComposeViewType;
		}
		set
		{
			ComposeViewType = value;
		}
	}

	public EComposeListType CurrentComposeListType
	{
		get
		{
			return ComposeListType;
		}
		set
		{
			ComposeListType = value;
		}
	}

	public int SelectedComposeLevel
	{
		get
		{
			return ComposeLevel;
		}
		set
		{
			ComposeLevel = value;
		}
	}

	public int CurrentComposeRoleId
	{
		get
		{
			return ComposeRoleId;
		}
		set
		{
			ComposeRoleId = value;
		}
	}

	public static ComposeModel Instance => _Instance;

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
		ComposeEnterFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ComposeEnterStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ComposeEnterFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ComposeEnterFlowId").Value
		};
		ComposeSuccessFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ComposeSuccessStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ComposeSuccessFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ComposeSuccessFlowId").Value
		};
		ComposeFailFlow = new PlayFlow
		{
			StateId = ConfigCommonParamById.GetIntConfig("ComposeFailStateId").Value,
			FlowListName = ConfigCommonParamById.GetStringConfig("ComposeFailFlowListName"),
			FlowId = ConfigCommonParamById.GetIntConfig("ComposeFailFlowId").Value
		};
		return true;
	}

	protected override bool OnClear()
	{
		ComposeEnterFlow = null;
		ComposeSuccessFlow = null;
		ComposeFailFlow = null;
		ClearComposeRoleItemDataList();
		return true;
	}

	public bool IsInPurificationList()
	{
		return ComposeDefine.IsPurificationLikeType(ComposeListType);
	}

	public void CreateComposeDataList(IList<OneSynthesisInfo> composeDataList)
	{
		CreateReagentProductionDataList(composeDataList);
		CreateStructureDataList(composeDataList);
		UpdatePurificationDataList(composeDataList);
		UpdateCollectDataList(composeDataList);
		CreateExchangeDataList();
	}

	public void UpdateComposeDataList(IList<OneSynthesisInfo> composeDataList)
	{
		UpdateReagentProductionDataList(composeDataList);
		UpdateStructureDataList(composeDataList);
		UpdatePurificationDataList(composeDataList);
		UpdateCollectDataList(composeDataList);
	}

	public void UpdateComposeByServerConfig(IList<OneSynthesisConfig> synthesisConfigs)
	{
		foreach (OneSynthesisConfig synthesisCfg in synthesisConfigs)
		{
			double num = (double)MathUtils.Instance.LongToNumber(synthesisCfg.LimitBeginTime) * TimeUtil.Instance.Millisecond;
			double num2 = (double)MathUtils.Instance.LongToNumber(synthesisCfg.LimitEndTime) * TimeUtil.Instance.Millisecond;
			int num3 = ReagentProductionDataList.FindIndex((IReagentProductionData v) => v.ConfigId == synthesisCfg.Id);
			if (num3 != -1)
			{
				if ((num == 0.0 && num2 == 0.0) || TimeUtil.Instance.IsInTimeSpan(num, num2))
				{
					ReagentProductionDataList[num3].ExistStartTime = num;
					ReagentProductionDataList[num3].ExistEndTime = num2;
				}
				else
				{
					ReagentProductionDataList.RemoveAt(num3);
				}
			}
		}
	}

	public void HideComposeDataList(IList<int> hideIdList)
	{
		HideStructureDataList(hideIdList);
	}

	public void CreateReagentProductionDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		if (ReagentProductionDataList == null)
		{
			ReagentProductionDataList = new List<IReagentProductionData>();
		}
		ReagentProductionDataList.Clear();
		IReadOnlyList<SynthesisFormula>? obj = ComposeConfig.Instance.GetComposeListByType(1) ?? Array.Empty<SynthesisFormula>();
		Dictionary<int, IReagentProductionData> dictionary = new Dictionary<int, IReagentProductionData>();
		foreach (SynthesisFormula item in obj)
		{
			SynthesisFormula current = item;
			Nullable config = ItemConfig.Instance.GetConfig(current.ItemId);
			IReagentProductionData reagentProductionData = new IReagentProductionData
			{
				MainType = EComposeListType.ReagentProduction,
				SubType = ESubComposeDataType.Compose,
				UniqueId = 0,
				ConfigId = current.Id,
				ComposeCount = 0,
				IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, current.Id),
				LastRoleId = 0
			};
			ItemInfo value = config.Value;
			reagentProductionData.Quality = value.QualityId;
			reagentProductionData.EffectType = current.TypeId;
			reagentProductionData.ExistStartTime = 0.0;
			reagentProductionData.ExistEndTime = 0.0;
			reagentProductionData.MadeCountInLimitTime = 0;
			reagentProductionData.TotalMakeCountInLimitTime = current.LimitCount;
			reagentProductionData.IsUnlock = 0;
			reagentProductionData.GroupId = 0;
			reagentProductionData.IsLimitForever = current.PermanentLimit;
			reagentProductionData.SortId = current.SortId;
			IReagentProductionData reagentProductionData2 = reagentProductionData;
			ReagentProductionDataList.Add(reagentProductionData2);
			dictionary[current.Id] = reagentProductionData2;
		}
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			SynthesisFormula value2 = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id).Value;
			if (value2.FormulaType == 1 && dictionary.TryGetValue(composeData.Id, out var value3))
			{
				value3.ConfigId = composeData.Id;
				value3.ComposeCount = composeData.Count;
				value3.IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, composeData.Id);
				value3.LastRoleId = composeData.LastRoleId;
				value3.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
				value3.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				value3.MadeCountInLimitTime = composeData.LimitSynthesisCount;
				value3.TotalMakeCountInLimitTime = composeData.LimitCount;
				value3.IsUnlock = 1;
			}
		}
	}

	public void UpdateReagentProductionDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0140: Unknown result type (might be due to invalid IL or missing references)
		//IL_0145: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c7: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		if (ReagentProductionDataList.Count <= 0)
		{
			return;
		}
		bool flag = false;
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id).Value;
			if (value.FormulaType != 1)
			{
				continue;
			}
			bool flag2 = false;
			foreach (IReagentProductionData reagentProductionData2 in ReagentProductionDataList)
			{
				if (composeData.Id == reagentProductionData2.ConfigId)
				{
					bool flag3 = reagentProductionData2.IsUnlock == 1;
					reagentProductionData2.ComposeCount = composeData.Count;
					reagentProductionData2.MadeCountInLimitTime = composeData.LimitSynthesisCount;
					reagentProductionData2.IsUnlock = 1;
					flag2 = true;
					if (!flag3)
					{
						flag = true;
					}
					break;
				}
			}
			if (!flag2)
			{
				Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id);
				ItemConfig instance = ItemConfig.Instance;
				value = synthesisFormulaById.Value;
				Nullable config = instance.GetConfig(value.ItemId);
				IReagentProductionData reagentProductionData = new IReagentProductionData
				{
					MainType = EComposeListType.ReagentProduction,
					SubType = ESubComposeDataType.Compose,
					UniqueId = 0,
					ConfigId = composeData.Id,
					ComposeCount = composeData.Count,
					IsNew = true,
					LastRoleId = composeData.LastRoleId
				};
				ItemInfo value2 = config.Value;
				reagentProductionData.Quality = value2.QualityId;
				value = synthesisFormulaById.Value;
				reagentProductionData.EffectType = value.TypeId;
				reagentProductionData.ExistStartTime = (double)composeData.LimitBeginTime * TimeUtil.Instance.Millisecond;
				reagentProductionData.ExistEndTime = (double)composeData.LimitEndTime * TimeUtil.Instance.Millisecond;
				reagentProductionData.MadeCountInLimitTime = composeData.LimitSynthesisCount;
				reagentProductionData.TotalMakeCountInLimitTime = composeData.LimitCount;
				reagentProductionData.IsUnlock = 1;
				reagentProductionData.GroupId = 0;
				value = synthesisFormulaById.Value;
				reagentProductionData.IsLimitForever = value.PermanentLimit;
				value = synthesisFormulaById.Value;
				reagentProductionData.SortId = value.SortId;
				IReagentProductionData item = reagentProductionData;
				flag = true;
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, composeData.Id);
				ReagentProductionDataList.Add(item);
			}
		}
		if (flag)
		{
			GenericPromptController.Instance.ShowPromptByCode("FormulaLearned");
		}
	}

	public void UnlockReagentProductionData(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(id);
		SynthesisFormula value = synthesisFormulaById.Value;
		if (value.FormulaType != 1)
		{
			return;
		}
		int i;
		for (i = 0; i < ReagentProductionDataList.Count; i++)
		{
			if (ReagentProductionDataList[i].SubType == ESubComposeDataType.ComposeMenu)
			{
				int configId = ReagentProductionDataList[i].ConfigId;
				value = synthesisFormulaById.Value;
				if (configId == value.FormulaItemId)
				{
					break;
				}
			}
		}
		ReagentProductionDataList.RemoveAt(i);
	}

	public List<IReagentProductionData>? GetReagentProductionDataList()
	{
		return ReagentProductionDataList;
	}

	public IReagentProductionData? GetReagentProductionDataById(int itemId)
	{
		foreach (IReagentProductionData reagentProductionData in ReagentProductionDataList)
		{
			if (itemId == reagentProductionData.ConfigId)
			{
				return reagentProductionData;
			}
		}
		return null;
	}

	public int GetReagentProductionRoleId(int itemId)
	{
		IReagentProductionData reagentProductionDataById = GetReagentProductionDataById(itemId);
		if (reagentProductionDataById != null)
		{
			_ = reagentProductionDataById.LastRoleId;
			if (reagentProductionDataById.LastRoleId > 0)
			{
				return reagentProductionDataById.LastRoleId;
			}
		}
		return PlayerInfoModel.Instance.GetPlayerRoleId();
	}

	public void CreateExchangeDataList()
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		if (ExchangeDataList == null)
		{
			ExchangeDataList = new List<IExchangeData>();
		}
		ExchangeDataList.Clear();
		IReadOnlyList<MaterialReplace>? obj = ComposeConfig.Instance.GetExchangeList() ?? new MaterialReplace[0];
		Dictionary<int, IExchangeData> dictionary = new Dictionary<int, IExchangeData>();
		foreach (MaterialReplace item in obj)
		{
			MaterialReplace current = item;
			Nullable config = ItemConfig.Instance.GetConfig(current.ItemId);
			IExchangeData exchangeData = new IExchangeData
			{
				MainType = EComposeListType.Exchange,
				ConfigId = current.ItemId,
				IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, current.ItemId),
				LastRoleId = 0
			};
			ItemInfo value = config.Value;
			exchangeData.Quality = value.QualityId;
			exchangeData.ExistStartTime = 0.0;
			exchangeData.ExistEndTime = 0.0;
			exchangeData.MadeCountInLimitTime = 0;
			exchangeData.TotalMakeCountInLimitTime = 0;
			exchangeData.IsUnlock = 1;
			exchangeData.ExchangeGroupId = current.GroupId;
			exchangeData.GroupId = current.ShowGroupId;
			exchangeData.IsLimitForever = false;
			exchangeData.SortId = current.SortId;
			exchangeData.ExchangeParam = current.ExchangeParam;
			IExchangeData exchangeData2 = exchangeData;
			FillExchangeParamInfo(exchangeData2, current.ExchangeParam);
			ExchangeDataList.Add(exchangeData2);
			dictionary[current.ItemId] = exchangeData2;
		}
	}

	private void FillExchangeParamInfo(IExchangeData exchangeData, int exchangeParamId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		exchangeData.ExchangeParamId = exchangeParamId;
		Nullable exchangeParamById = ComposeConfig.Instance.GetExchangeParamById(exchangeParamId);
		if (exchangeParamById.HasValue)
		{
			ExchangeParam value = exchangeParamById.Value;
			exchangeData.IsSingleDirection = value.IsSingleDirection;
			value = exchangeParamById.Value;
			Nullable target = value.Target;
			if (target.HasValue)
			{
				IntPair value2 = target.Value;
				int item = value2.Item1;
				exchangeData.ExchangeTarget = item;
				value2 = target.Value;
				exchangeData.ExchangeConsume = value2.Item2;
			}
			ComposeConfig instance = ComposeConfig.Instance;
			value = exchangeParamById.Value;
			Nullable exchangeTypeById = instance.GetExchangeTypeById(value.ExchangeType);
			if (exchangeTypeById.HasValue)
			{
				ExchangeType value3 = exchangeTypeById.Value;
				exchangeData.ExchangeTypeId = value3.Id;
				value3 = exchangeTypeById.Value;
				exchangeData.ExchangeTypeDesc = value3.Desc ?? "";
			}
		}
	}

	public IExchangeData? GetExchangeDataById(int id)
	{
		foreach (IExchangeData exchangeData in ExchangeDataList)
		{
			if (id == exchangeData.ConfigId)
			{
				return exchangeData;
			}
		}
		return null;
	}

	public List<IExchangeData>? GetExchangeDataList()
	{
		return ExchangeDataList;
	}

	public List<ISingleItemInfo> GetExchangeMaterialListByGroupIdAndQualityId(int groupId, int quality)
	{
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		if (!ExchangeItemBaseMap.TryGetValue(groupId, out List<int> value))
		{
			return list;
		}
		foreach (int item in value)
		{
			CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(item);
			if (commonItemData != null && commonItemData.GetQuality() == quality)
			{
				list.Add(new ISingleItemInfo
				{
					Proto_ItemId = commonItemData.GetConfigId(),
					Proto_ItemNum = commonItemData.GetCount(),
					Proto_IsUnlock = true
				});
			}
		}
		return list;
	}

	public List<ISingleItemInfo> GetExchangeMaterialListByGroupId(int groupId)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		IReadOnlyList<MaterialReplace> exchangeByGroupId = ComposeConfig.Instance.GetExchangeByGroupId(groupId);
		if (exchangeByGroupId == null)
		{
			return list;
		}
		foreach (MaterialReplace item in exchangeByGroupId)
		{
			MaterialReplace current = item;
			CommonItemData commonItemData = InventoryModel.Instance.GetCommonItemData(current.ItemId);
			list.Add(new ISingleItemInfo
			{
				Proto_ItemId = current.ItemId,
				Proto_ItemNum = (commonItemData?.GetCount() ?? 0),
				Proto_IsUnlock = true
			});
		}
		return list;
	}

	public bool CheckCanReagentProduction(int id)
	{
		EBaseItemDataCheckMask checkFlags = (EBaseItemDataCheckMask)239;
		return CheckBaseItemData(GetReagentProductionDataById(id), checkFlags);
	}

	public bool CheckCanPurification(int id)
	{
		EBaseItemDataCheckMask checkFlags = (EBaseItemDataCheckMask)239;
		return CheckBaseItemData(GetPurificationDataById(id), checkFlags);
	}

	public bool CheckCanStructure(int id)
	{
		EBaseItemDataCheckMask checkFlags = (EBaseItemDataCheckMask)239;
		return CheckBaseItemData(GetStructureDataById(id), checkFlags);
	}

	public bool CheckCanExchange(int id)
	{
		EBaseItemDataCheckMask checkFlags = (EBaseItemDataCheckMask)19;
		return CheckBaseItemData(GetExchangeDataById(id), checkFlags);
	}

	public bool CheckBaseItemData(IBaseItemData data, EBaseItemDataCheckMask checkFlags = EBaseItemDataCheckMask.All)
	{
		return (byte)(1u & (((int)(checkFlags & EBaseItemDataCheckMask.Unlock) <= 0 || CheckUnlock(data)) ? 1u : 0u) & (((int)(checkFlags & EBaseItemDataCheckMask.LimitCount) <= 0 || CheckLimitCount(data)) ? 1u : 0u) & (((int)(checkFlags & EBaseItemDataCheckMask.CoinEnough) <= 0 || CheckCoinEnough(data.ConfigId)) ? 1u : 0u) & (((int)(checkFlags & EBaseItemDataCheckMask.ComposeMaterialEnough) <= 0 || CheckComposeMaterialEnough(data.ConfigId)) ? 1u : 0u) & (((int)(checkFlags & EBaseItemDataCheckMask.ExchangeMaterialEnough) <= 0 || CheckExchangeMaterialEnough(data.ConfigId)) ? 1u : 0u)) != 0;
	}

	public bool CheckCoinEnough(int id)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(id);
		if (!synthesisFormulaById.HasValue)
		{
			Log.Instance.Warn((ELogModule)176, (ELogAuthor)75, "合成配方不存在, 跳过CheckCoinEnough检查", new ReadOnlySpan<(string, object)>(("id=", (object)id)));
			return true;
		}
		List<OneItemConfig> list = new List<OneItemConfig>();
		int num = 0;
		while (true)
		{
			int num2 = num;
			SynthesisFormula value = synthesisFormulaById.Value;
			if (num2 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaById.Value;
			list.Add(value.ConsumeItems(num).Value);
			num++;
		}
		return InventoryModel.Instance.CheckIsCoinEnough(ComposeController.Instance.ComposeCoinId, list);
	}

	public bool CheckLimitCount(IBaseItemData data)
	{
		if (data.TotalMakeCountInLimitTime > 0)
		{
			return data.MadeCountInLimitTime < data.TotalMakeCountInLimitTime;
		}
		return true;
	}

	public bool CheckUnlock(IBaseItemData data)
	{
		return data.IsUnlock > 0;
	}

	public bool CheckComposeMaterialEnough(int id)
	{
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (IsInPurificationList())
		{
			return CheckComposeMaterialEnoughPurification(id);
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(id);
		if (!synthesisFormulaById.HasValue)
		{
			Log.Instance.Warn((ELogModule)176, (ELogAuthor)75, "合成配方不存在, 跳过CheckComposeMaterialEnough检查", new ReadOnlySpan<(string, object)>(("id=", (object)id)));
			return true;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			SynthesisFormula value = synthesisFormulaById.Value;
			if (num2 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaById.Value;
			OneItemConfig value2 = value.ConsumeItems(num).Value;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(value2.ItemId);
			if (value2.Count > itemCountByConfigId)
			{
				return false;
			}
			num++;
		}
		return true;
	}

	public int GetExchangeCountByTargetId(int targetId)
	{
		IExchangeData exchangeDataById = GetExchangeDataById(targetId);
		return GetExchangeCountByData(exchangeDataById);
	}

	public int GetExchangeCountByData(IExchangeData? exchangeData)
	{
		if (exchangeData != null && exchangeData.ExchangeConsume > 0)
		{
			return exchangeData.ExchangeConsume;
		}
		return 2;
	}

	public bool CheckExchangeMaterialEnough(int id)
	{
		IExchangeData exchangeDataById = GetExchangeDataById(id);
		if (exchangeDataById == null)
		{
			Log.Instance.Warn((ELogModule)176, (ELogAuthor)75, "置换数据不存在, 跳过CheckExchangeMaterialEnough检查", new ReadOnlySpan<(string, object)>(("id=", (object)id)));
			return true;
		}
		foreach (ISingleItemInfo item in GetExchangeMaterialListByGroupId(exchangeDataById.ExchangeGroupId))
		{
			if (item.Proto_ItemId != id && CanUseAsExchangeMaterial(item.Proto_ItemId, id) && item.Proto_ItemNum >= GetExchangeCountByData(exchangeDataById))
			{
				return true;
			}
		}
		return false;
	}

	public bool CanUseAsExchangeMaterial(int materialItemId, int targetItemId)
	{
		IExchangeData exchangeDataById = GetExchangeDataById(materialItemId);
		if (exchangeDataById == null)
		{
			return true;
		}
		if (!exchangeDataById.IsSingleDirection)
		{
			return true;
		}
		return exchangeDataById.ExchangeTarget == targetItemId;
	}

	public void CreateStructureDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0169: Unknown result type (might be due to invalid IL or missing references)
		//IL_016e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		//IL_0189: Unknown result type (might be due to invalid IL or missing references)
		//IL_02ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_02bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_033e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0343: Unknown result type (might be due to invalid IL or missing references)
		//IL_0354: Unknown result type (might be due to invalid IL or missing references)
		//IL_0359: Unknown result type (might be due to invalid IL or missing references)
		if (StructureDataList == null)
		{
			StructureDataList = new List<IStructureData>();
		}
		StructureDataList.Clear();
		IReadOnlyList<SynthesisFormula>? obj = ComposeConfig.Instance.GetComposeListByType(2) ?? Array.Empty<SynthesisFormula>();
		Dictionary<int, IStructureData> dictionary = new Dictionary<int, IStructureData>();
		ItemInfo value;
		foreach (SynthesisFormula item in obj)
		{
			SynthesisFormula current = item;
			if (current.FormulaItemId > 0)
			{
				Nullable config = ItemConfig.Instance.GetConfig(current.ItemId);
				IStructureData structureData = new IStructureData
				{
					MainType = EComposeListType.Structure,
					SubType = ESubStructureDataType.StructureMenu,
					ConfigId = current.Id,
					StructureCount = 0,
					IsNew = false,
					LastRoleId = 0
				};
				value = config.Value;
				structureData.Quality = value.QualityId;
				structureData.ExistStartTime = 0.0;
				structureData.ExistEndTime = 0.0;
				structureData.MadeCountInLimitTime = 0;
				structureData.TotalMakeCountInLimitTime = 0;
				structureData.IsUnlock = 0;
				structureData.GroupId = 0;
				structureData.IsLimitForever = current.PermanentLimit;
				structureData.SortId = current.SortId;
				IStructureData structureData2 = structureData;
				dictionary[structureData2.ConfigId] = structureData2;
				StructureDataList.Add(structureData2);
			}
		}
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id);
			SynthesisFormula value2 = synthesisFormulaById.Value;
			if (value2.FormulaType == 2)
			{
				ItemConfig instance = ItemConfig.Instance;
				value2 = synthesisFormulaById.Value;
				Nullable config2 = instance.GetConfig(value2.ItemId);
				IStructureData structureData3 = null;
				if (dictionary.ContainsKey(composeData.Id))
				{
					structureData3 = dictionary[composeData.Id];
					structureData3.StructureCount = composeData.Count;
					structureData3.IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, composeData.Id);
					structureData3.LastRoleId = composeData.LastRoleId;
					structureData3.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
					structureData3.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
					structureData3.MadeCountInLimitTime = composeData.LimitSynthesisCount;
					structureData3.TotalMakeCountInLimitTime = composeData.LimitCount;
					structureData3.IsUnlock = 1;
					continue;
				}
				IStructureData structureData4 = new IStructureData
				{
					MainType = EComposeListType.Structure,
					SubType = ESubStructureDataType.Structure,
					ConfigId = composeData.Id,
					StructureCount = composeData.Count,
					IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, composeData.Id),
					LastRoleId = composeData.LastRoleId
				};
				value = config2.Value;
				structureData4.Quality = value.QualityId;
				structureData4.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
				structureData4.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				structureData4.MadeCountInLimitTime = composeData.LimitSynthesisCount;
				structureData4.TotalMakeCountInLimitTime = composeData.LimitCount;
				structureData4.IsUnlock = 1;
				structureData4.GroupId = 0;
				value2 = synthesisFormulaById.Value;
				structureData4.IsLimitForever = value2.PermanentLimit;
				value2 = synthesisFormulaById.Value;
				structureData4.SortId = value2.SortId;
				structureData3 = structureData4;
				StructureDataList.Add(structureData3);
			}
		}
	}

	public void UpdateStructureDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		//IL_0108: Unknown result type (might be due to invalid IL or missing references)
		//IL_0159: Unknown result type (might be due to invalid IL or missing references)
		//IL_015e: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01de: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f4: Unknown result type (might be due to invalid IL or missing references)
		if (StructureDataList == null || StructureDataList.Count <= 0)
		{
			return;
		}
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id);
			SynthesisFormula value = synthesisFormulaById.Value;
			if (value.FormulaType != 2)
			{
				continue;
			}
			bool flag = false;
			bool flag2 = false;
			foreach (IStructureData structureData2 in StructureDataList)
			{
				if (composeData.Id == structureData2.ConfigId)
				{
					structureData2.StructureCount = composeData.Count;
					structureData2.MadeCountInLimitTime = composeData.LimitSynthesisCount;
					flag = true;
					flag2 = structureData2.IsUnlock == 0;
					structureData2.IsUnlock = 1;
					break;
				}
			}
			if (flag2 || !flag)
			{
				NewFlagModel.Instance.AddNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, composeData.Id);
				GenericPromptController.Instance.ShowPromptByCode("FormulaLearned");
			}
			if (!flag)
			{
				ItemConfig instance = ItemConfig.Instance;
				value = synthesisFormulaById.Value;
				Nullable config = instance.GetConfig(value.ItemId);
				IStructureData structureData = new IStructureData
				{
					MainType = EComposeListType.Structure,
					SubType = ESubStructureDataType.Structure,
					ConfigId = composeData.Id,
					StructureCount = composeData.Count,
					IsNew = true,
					LastRoleId = composeData.LastRoleId
				};
				ItemInfo value2 = config.Value;
				structureData.Quality = value2.QualityId;
				structureData.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
				structureData.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
				structureData.MadeCountInLimitTime = composeData.LimitSynthesisCount;
				structureData.TotalMakeCountInLimitTime = composeData.LimitCount;
				structureData.IsUnlock = 1;
				structureData.GroupId = 0;
				value = synthesisFormulaById.Value;
				structureData.IsLimitForever = value.PermanentLimit;
				value = synthesisFormulaById.Value;
				structureData.SortId = value.SortId;
				IStructureData item = structureData;
				StructureDataList.Add(item);
			}
		}
	}

	public void UnlockStructureData(int id)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(id);
		SynthesisFormula value = synthesisFormulaById.Value;
		if (value.FormulaType != 2)
		{
			return;
		}
		int i;
		for (i = 0; i < StructureDataList.Count; i++)
		{
			if (StructureDataList[i].SubType == ESubStructureDataType.StructureMenu)
			{
				int configId = StructureDataList[i].ConfigId;
				value = synthesisFormulaById.Value;
				if (configId == value.FormulaItemId)
				{
					break;
				}
			}
		}
		StructureDataList.RemoveAt(i);
	}

	public void HideStructureDataList(IList<int> idList)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (int id in idList)
		{
			SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(id).Value;
			if (value.FormulaType == 2)
			{
				int i;
				for (i = 0; i < StructureDataList.Count && StructureDataList[i].ConfigId != id; i++)
				{
				}
				StructureDataList.RemoveAt(i);
			}
		}
	}

	public List<IStructureData>? GetStructureDataList()
	{
		return StructureDataList;
	}

	public IStructureData? GetStructureDataById(int id)
	{
		foreach (IStructureData structureData in StructureDataList)
		{
			if (id == structureData.ConfigId)
			{
				return structureData;
			}
		}
		return null;
	}

	public int GetStructureRoleId(int itemId)
	{
		IStructureData structureDataById = GetStructureDataById(itemId);
		if (structureDataById != null && structureDataById.LastRoleId > 0)
		{
			return structureDataById.LastRoleId;
		}
		return PlayerInfoModel.Instance.GetPlayerRoleId();
	}

	public List<SingleItemInfo>? GetCurrentComposeMaterialList()
	{
		if (ComposeListType == EComposeListType.Collect)
		{
			return CollectComposeMaterialList;
		}
		return PurificationComposeMaterialList;
	}

	public void SetCurrentComposeMaterialList(List<SingleItemInfo>? list)
	{
		if (ComposeListType == EComposeListType.Collect)
		{
			CollectComposeMaterialList = list;
		}
		else
		{
			PurificationComposeMaterialList = list;
		}
	}

	public void CreatePurificationDataList()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0158: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		if (PurificationDataList == null)
		{
			PurificationDataList = new List<IPurificationData>();
		}
		if (CollectDataList == null)
		{
			CollectDataList = new List<ICollectData>();
		}
		foreach (SynthesisFormula item3 in ComposeConfig.Instance.GetComposeListByType(3))
		{
			SynthesisFormula current = item3;
			Nullable config = ItemConfig.Instance.GetConfig(current.ItemId);
			ItemInfo value;
			if (current.IsCollect)
			{
				ICollectData collectData = new ICollectData
				{
					MainType = EComposeListType.Collect,
					ConfigId = current.Id,
					IsUnlock = 0,
					IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, current.Id)
				};
				value = config.Value;
				collectData.Quality = value.QualityId;
				collectData.LastRoleId = 0;
				collectData.ExistStartTime = 0.0;
				collectData.ExistEndTime = 0.0;
				collectData.MadeCountInLimitTime = 0;
				collectData.TotalMakeCountInLimitTime = 0;
				collectData.IsLimitForever = current.PermanentLimit;
				collectData.GroupId = current.ItemGroup;
				collectData.SortId = current.SortId;
				ICollectData item = collectData;
				CollectDataList.Add(item);
			}
			else
			{
				IPurificationData purificationData = new IPurificationData
				{
					MainType = EComposeListType.Purification,
					ConfigId = current.Id,
					IsUnlock = 0,
					IsNew = NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.ComposeLevelKey, current.Id)
				};
				value = config.Value;
				purificationData.Quality = value.QualityId;
				purificationData.LastRoleId = 0;
				purificationData.ExistStartTime = 0.0;
				purificationData.ExistEndTime = 0.0;
				purificationData.MadeCountInLimitTime = 0;
				purificationData.TotalMakeCountInLimitTime = 0;
				purificationData.IsLimitForever = current.PermanentLimit;
				purificationData.GroupId = current.ItemGroup;
				purificationData.SortId = current.SortId;
				IPurificationData item2 = purificationData;
				PurificationDataList.Add(item2);
			}
		}
	}

	public void UpdatePurificationDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (PurificationDataList == null || PurificationDataList.Count <= 0)
		{
			return;
		}
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id);
			SynthesisFormula value = synthesisFormulaById.Value;
			if (value.FormulaType != 3)
			{
				continue;
			}
			value = synthesisFormulaById.Value;
			if (value.IsCollect)
			{
				continue;
			}
			foreach (IPurificationData purificationData in PurificationDataList)
			{
				if (composeData.Id == purificationData.ConfigId)
				{
					purificationData.IsUnlock = 1;
					purificationData.LastRoleId = composeData.LastRoleId;
					purificationData.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
					purificationData.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
					purificationData.MadeCountInLimitTime = composeData.LimitSynthesisCount;
					purificationData.TotalMakeCountInLimitTime = composeData.LimitCount;
					break;
				}
			}
		}
	}

	public List<IPurificationData>? GetPurificationDataList()
	{
		return PurificationDataList;
	}

	public IPurificationData? GetPurificationDataById(int id)
	{
		foreach (IPurificationData purificationData in PurificationDataList)
		{
			if (id == purificationData.ConfigId)
			{
				return purificationData;
			}
		}
		return null;
	}

	public int GetPurificationRoleId(int itemId)
	{
		IPurificationData purificationDataById = GetPurificationDataById(itemId);
		if (purificationDataById != null)
		{
			_ = purificationDataById.LastRoleId;
			if (purificationDataById.LastRoleId > 0)
			{
				return purificationDataById.LastRoleId;
			}
		}
		return PlayerInfoModel.Instance.GetPlayerRoleId();
	}

	public List<ICollectData>? GetCollectDataList()
	{
		return CollectDataList;
	}

	public ICollectData? GetCollectDataById(int id)
	{
		foreach (ICollectData collectData in CollectDataList)
		{
			if (id == collectData.ConfigId)
			{
				return collectData;
			}
		}
		return null;
	}

	public int GetCollectRoleId(int itemId)
	{
		ICollectData collectDataById = GetCollectDataById(itemId);
		if (collectDataById != null)
		{
			_ = collectDataById.LastRoleId;
			if (collectDataById.LastRoleId > 0)
			{
				return collectDataById.LastRoleId;
			}
		}
		return PlayerInfoModel.Instance.GetPlayerRoleId();
	}

	public void UpdateCollectDataList(IList<OneSynthesisInfo> composeDataList)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (CollectDataList == null || CollectDataList.Count <= 0)
		{
			return;
		}
		foreach (OneSynthesisInfo composeData in composeDataList)
		{
			Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(composeData.Id);
			SynthesisFormula value = synthesisFormulaById.Value;
			if (value.FormulaType != 3)
			{
				continue;
			}
			value = synthesisFormulaById.Value;
			if (!value.IsCollect)
			{
				continue;
			}
			foreach (ICollectData collectData in CollectDataList)
			{
				if (composeData.Id == collectData.ConfigId)
				{
					collectData.IsUnlock = 1;
					collectData.LastRoleId = composeData.LastRoleId;
					collectData.ExistStartTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitBeginTime) * TimeUtil.Instance.Millisecond;
					collectData.ExistEndTime = (double)MathUtils.Instance.LongToNumber(composeData.LimitEndTime) * TimeUtil.Instance.Millisecond;
					collectData.MadeCountInLimitTime = composeData.LimitSynthesisCount;
					collectData.TotalMakeCountInLimitTime = composeData.LimitCount;
					break;
				}
			}
		}
	}

	public bool CheckCanCollect(int id)
	{
		EBaseItemDataCheckMask checkFlags = (EBaseItemDataCheckMask)239;
		return CheckBaseItemData(GetCollectDataById(id), checkFlags);
	}

	public void CreateComposeLevelInfo(SynthesisLevelInfo composeInfo)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		UpdateComposeInfo(composeInfo);
		ComposeLevelMap = new Dictionary<int, SynthesisLevel>();
		foreach (SynthesisLevel item in ComposeConfig.Instance.GetComposeLevel())
		{
			SynthesisLevel current = item;
			ComposeLevelMap[current.Id] = current;
		}
	}

	public void UpdateComposeInfo(SynthesisLevelInfo composeInfo)
	{
		int addExp = 0;
		if (ComposeLevelInfo != null)
		{
			LastExp = ComposeLevelInfo.TotalProficiency;
			addExp = composeInfo.TotalProficiency - ComposeLevelInfo.TotalProficiency;
		}
		ComposeLevelInfo = new IComposeLevelInfoData
		{
			ComposeLevel = composeInfo.Level,
			TotalProficiency = composeInfo.TotalProficiency,
			AddExp = addExp
		};
	}

	public IComposeLevelInfoData? GetComposeInfo()
	{
		return ComposeLevelInfo;
	}

	public void CleanAddExp()
	{
		ComposeLevelInfo.AddExp = 0;
	}

	public Nullable GetComposeLevelByLevel(int level)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return ComposeLevelMap[level];
	}

	public int GetComposeMaxLevel()
	{
		return ComposeLevelMap.Count;
	}

	public int GetSumExpByLevel(int level)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int composeMaxLevel = GetComposeMaxLevel();
		int num = level + 1;
		if (num > composeMaxLevel)
		{
			num = composeMaxLevel;
		}
		SynthesisLevel value = GetComposeLevelByLevel(num).Value;
		return value.Completeness;
	}

	public int GetDropIdByLevel(int level)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int composeMaxLevel = GetComposeMaxLevel();
		int num = level + 1;
		if (num > composeMaxLevel)
		{
			return -1;
		}
		SynthesisLevel value = GetComposeLevelByLevel(num).Value;
		return value.DropIds;
	}

	public List<ISingleItemInfo> GetComposeMaterialList(int itemId)
	{
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		List<ISingleItemInfo> list = new List<ISingleItemInfo>();
		if (IsInPurificationList())
		{
			list = GetComposeMaterialListPurification(itemId);
			if (list.Count > 0)
			{
				return list;
			}
		}
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(itemId);
		int num = 0;
		while (true)
		{
			int num2 = num;
			SynthesisFormula value = synthesisFormulaById.Value;
			if (num2 >= value.ConsumeItemsLength)
			{
				break;
			}
			value = synthesisFormulaById.Value;
			OneItemConfig value2 = value.ConsumeItems(num).Value;
			list.Add(new ISingleItemInfo
			{
				Proto_ItemId = value2.ItemId,
				Proto_ItemNum = value2.Count,
				Proto_IsUnlock = true
			});
			num++;
		}
		return list;
	}

	public void UpdateComposeItemList(IList<SingleItemInfo> itemList)
	{
		if (ComposeItemList == null)
		{
			ComposeItemList = new List<ICommonPopItemData>();
		}
		ComposeItemList.Clear();
		foreach (SingleItemInfo item in itemList)
		{
			ComposeItemList.Add(new ICommonPopItemData
			{
				ItemId = item.ItemId,
				ItemNum = item.ItemNum
			});
		}
	}

	public List<ICommonPopItemData>? GetComposeItemList()
	{
		return ComposeItemList;
	}

	public string GetComposeText(int itemId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(itemId);
		ComposeConfig instance = ComposeConfig.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		return instance.GetLocalText(value.Name);
	}

	public int GetComposeId(int itemId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		SynthesisFormula value = ComposeConfig.Instance.GetSynthesisFormulaById(itemId).Value;
		return value.ItemId;
	}

	public void UpdateHelpRoleItemDataList()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		if (ComposeRoleItemDataList == null)
		{
			ComposeRoleItemDataList = new List<ICommonRoleItemData>();
		}
		ComposeRoleItemDataList.Clear();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			List<ICommonRoleItemData>? composeRoleItemDataList = ComposeRoleItemDataList;
			ICommonRoleItemData commonRoleItemData = new ICommonRoleItemData
			{
				RoleId = roleInstance.GetRoleId(),
				RoleName = roleInstance.GetRoleRealName()
			};
			RoleInfo roleConfig = roleInstance.GetRoleConfig();
			commonRoleItemData.RoleIcon = roleConfig.RoleHeadIcon;
			commonRoleItemData.IsBuff = false;
			commonRoleItemData.ItemId = 0;
			composeRoleItemDataList.Add(commonRoleItemData);
		}
	}

	public void ClearComposeRoleItemDataList()
	{
		ComposeRoleItemDataList = null;
	}

	public List<ICommonRoleItemData> GetHelpRoleItemDataList(int itemId)
	{
		if (ComposeRoleItemDataList == null)
		{
			UpdateHelpRoleItemDataList();
		}
		foreach (ICommonRoleItemData composeRoleItemData in ComposeRoleItemDataList)
		{
			composeRoleItemData.ItemId = itemId;
			composeRoleItemData.IsBuff = ComposeController.Instance.CheckIsBuff(composeRoleItemData.RoleId, itemId);
		}
		ComposeRoleItemDataList.Sort(SortHelpRoleItemDataList);
		return ComposeRoleItemDataList;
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

	public List<IBaseItemData> GetSameGroupItem(IBaseItemData data)
	{
		List<IBaseItemData> list = new List<IBaseItemData>();
		int groupId = data.GroupId;
		switch (data.MainType)
		{
		case EComposeListType.Purification:
			foreach (IPurificationData purificationData in PurificationDataList)
			{
				if (purificationData.GroupId == groupId)
				{
					list.Add(purificationData);
				}
			}
			break;
		case EComposeListType.Collect:
			foreach (ICollectData collectData in CollectDataList)
			{
				if (collectData.GroupId == groupId)
				{
					list.Add(collectData);
				}
			}
			break;
		case EComposeListType.Exchange:
			foreach (IExchangeData exchangeData in ExchangeDataList)
			{
				if (exchangeData.GroupId == groupId)
				{
					list.Add(exchangeData);
				}
			}
			break;
		}
		NoLinq.SortStable<IBaseItemData>(list, (Comparison<IBaseItemData>)((IBaseItemData left, IBaseItemData right) => left.Quality.CompareTo(right.Quality)));
		return list;
	}

	public List<IComposeItemData> CalculateNeedComposeMaterialList(int configId, int count)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(configId);
		if (!synthesisFormulaById.HasValue)
		{
			return new List<IComposeItemData>();
		}
		ComposePopupModel instance = ComposePopupModel.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		List<IComposeItemData> list = instance.CalcMaterialListPurification(value.ItemId, count, useGift: false);
		if (list == null || list.Count <= 0)
		{
			value = synthesisFormulaById.Value;
			OneItemConfig value2 = value.ConsumeItems(0).Value;
			int num = 1;
			List<IComposeItemData> list2 = new List<IComposeItemData>(num);
			CollectionsMarshal.SetCount(list2, num);
			Span<IComposeItemData> span = CollectionsMarshal.AsSpan(list2);
			int index = 0;
			span[index] = new IComposeItemData
			{
				ItemId = value2.ItemId,
				RequiredNum = value2.Count
			};
			return list2;
		}
		return list;
	}

	public int GetMaxCreateCountPurification(int configId, IBaseItemData? itemData = null)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(configId);
		if (!synthesisFormulaById.HasValue)
		{
			return 0;
		}
		ComposePopupModel instance = ComposePopupModel.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		int maxCreateCountPurification = instance.GetMaxCreateCountPurification(value.ItemId, useGift: false);
		if (itemData == null)
		{
			return maxCreateCountPurification;
		}
		if (itemData.TotalMakeCountInLimitTime <= 0)
		{
			return maxCreateCountPurification;
		}
		int val = itemData.TotalMakeCountInLimitTime - itemData.MadeCountInLimitTime;
		return Math.Min(maxCreateCountPurification, val);
	}

	private List<ISingleItemInfo> GetComposeMaterialListPurification(int formulaId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable synthesisFormulaById = ComposeConfig.Instance.GetSynthesisFormulaById(formulaId);
		if (!synthesisFormulaById.HasValue)
		{
			return new List<ISingleItemInfo>();
		}
		ComposePopupModel instance = ComposePopupModel.Instance;
		SynthesisFormula value = synthesisFormulaById.Value;
		List<IComposeItemData>? obj = instance.GetComposeMaterialListPurification(value.ItemId) ?? new List<IComposeItemData>();
		List<ISingleItemInfo> list = new List<ISingleItemInfo>(obj.Count);
		foreach (IComposeItemData item in obj)
		{
			list.Add(new ISingleItemInfo
			{
				Proto_ItemId = item.ItemId,
				Proto_ItemNum = item.RequiredNum,
				Proto_IsUnlock = true
			});
		}
		return list;
	}

	private bool CheckComposeMaterialEnoughPurification(int id)
	{
		if (!ComposeConfig.Instance.GetSynthesisFormulaById(id).HasValue)
		{
			Log.Instance.Warn((ELogModule)176, (ELogAuthor)75, "合成配方不存在, 跳过CheckComposeMaterialEnough检查", new ReadOnlySpan<(string, object)>(("id=", (object)id)));
			return true;
		}
		return GetMaxCreateCountPurification(id) > 0;
	}

	public static ComposeModel GetOrCreateInstance()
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
		_Instance = new ComposeModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ComposeModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
