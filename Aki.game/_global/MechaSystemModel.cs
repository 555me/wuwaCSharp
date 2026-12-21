using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Game.Module.MechaSystem.Data;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using UnrealEngine;

[Model(0)]
public class MechaSystemModel : ModelBase
{
	private readonly Dictionary<int, MechaInstanceData> MechaDataMap = new Dictionary<int, MechaInstanceData>();

	private readonly Dictionary<int, MechaPreviewData> MechaPreviewDataMap = new Dictionary<int, MechaPreviewData>();

	private readonly Dictionary<int, MechaTrialData> MechaTrialDataMap = new Dictionary<int, MechaTrialData>();

	private readonly MechaDiyData DiyData = new MechaDiyData();

	private readonly Dictionary<int, int> SkillModelIdMap = new Dictionary<int, int>();

	private int ExpItemGainedDailyInternal;

	private readonly HashSet<int> UnlockedFreeStunts = new HashSet<int>();

	private readonly HashSet<int> UnlockedDynamicStunts = new HashSet<int>();

	private readonly HashSet<int> PendingStuntRedDotIds = new HashSet<int>();

	private bool IsStuntStorageInitialized;

	private bool? SkillRecommendSwitch;

	private bool? SkillBriefDescriptionSwitch;

	private static MechaSystemModel? _Instance;

	public int ExpItemGainedDaily
	{
		get
		{
			return ExpItemGainedDailyInternal;
		}
		set
		{
			ExpItemGainedDailyInternal = value;
			EventSystem.Instance.Emit(EEventName.MechaExpGainedDailyChanged);
		}
	}

	public static MechaSystemModel Instance => _Instance;

	protected override bool OnInit()
	{
		return true;
	}

	protected override bool OnClear()
	{
		MechaDataMap.Clear();
		MechaPreviewDataMap.Clear();
		MechaTrialDataMap.Clear();
		DiyData.Clear();
		SkillModelIdMap.Clear();
		UnlockedFreeStunts.Clear();
		UnlockedDynamicStunts.Clear();
		PendingStuntRedDotIds.Clear();
		IsStuntStorageInitialized = false;
		return true;
	}

	public MechaDiyData GetDiyData()
	{
		return DiyData;
	}

	public bool IsPresetCountReached(int modelId)
	{
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("MechaCustomPresetMax").GetValueOrDefault();
		int num = NoLinq.Count<MechaPresetPlanData>((IEnumerable<MechaPresetPlanData>)DiyData.GetPresetPlans(), (Func<MechaPresetPlanData, bool>)((MechaPresetPlanData preset) => preset.GetModelId() == modelId));
		if (valueOrDefault > 0)
		{
			return num >= valueOrDefault;
		}
		return true;
	}

	public bool CanShowDevelopRedDot(EMechaSystemMode mode, int modelId)
	{
		if (mode == EMechaSystemMode.Normal && IsMechaOwned(modelId))
		{
			MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
			if (ownedMechaData != null)
			{
				return !ownedMechaData.IsTrialMecha();
			}
		}
		return false;
	}

	public bool CanCheckMechaDevelopRedDot(int modelId)
	{
		if (modelId > 0 && FunctionModel.Instance.IsOpen(EFunctionType.MechaDevelop) && IsMechaOwned(modelId))
		{
			MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
			if (ownedMechaData != null)
			{
				return !ownedMechaData.IsTrialMecha();
			}
		}
		return false;
	}

	public bool HasMechaModelRedDot(int modelId)
	{
		if (CanCheckMechaDevelopRedDot(modelId))
		{
			if (!HasAttributeTabRedDot(modelId) && !HasDiyTabRedDot(modelId) && !HasSkillTabRedDot(modelId))
			{
				return HasStuntTabRedDot(modelId);
			}
			return true;
		}
		return false;
	}

	public bool HasEquippedMechaDevelopRedDot()
	{
		return HasMechaModelRedDot(DiyData.GetModelEquipped());
	}

	public bool HasAttributeTabRedDot(int modelId)
	{
		return CanMechaLevelUp(modelId);
	}

	public bool HasDiyTabRedDot(int modelId)
	{
		if (!HasAnyDiyItemRedDot())
		{
			return false;
		}
		if (HasNewSceneRedDot())
		{
			return true;
		}
		for (int i = 1; i <= 5; i++)
		{
			if (HasPartTypeRedDot(modelId, i))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasSkillTabRedDot(int modelId)
	{
		if (!CanCheckMechaDevelopRedDot(modelId))
		{
			return false;
		}
		foreach (int mechaUpgradeableSkillId in GetMechaUpgradeableSkillIds(modelId))
		{
			if (CanMechaSkillUp(modelId, mechaUpgradeableSkillId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasStuntTabRedDot(int modelId)
	{
		if (!HasStuntTypeRedDot(modelId, EMechaStuntType.FreeStunt))
		{
			return HasStuntTypeRedDot(modelId, EMechaStuntType.DynamicStunt);
		}
		return true;
	}

	public bool CanMechaLevelUp(int modelId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
		if (ownedMechaData != null && !ownedMechaData.IsTrialMecha() && !ownedMechaData.IsMaxLevel() && MechaSystemConfig.Instance.ExpItemId > 0)
		{
			Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(modelId, ownedMechaData.GetLevel() + 1);
			if (mechaLevelConfig.HasValue)
			{
				MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
				return InventoryModel.Instance.GetItemCountByConfigId(MechaSystemConfig.Instance.ExpItemId) >= valueOrDefault.Exp;
			}
		}
		return false;
	}

	public int GetMechaLevel(int modelId)
	{
		return GetMechaData(modelId).GetLevel();
	}

	public IReadOnlyList<MechaAttrDisplayInfo> GetMechaAttrDisplayInfoForAttrTabView(int modelId, int level)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_016d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0172: Unknown result type (might be due to invalid IL or missing references)
		//IL_017e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_01eb: Unknown result type (might be due to invalid IL or missing references)
		//IL_01d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		MechaBaseData mechaData = GetMechaData(modelId);
		HashSet<int> hashSet = new HashSet<int>();
		if (level > 1)
		{
			Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(mechaData.GetModelId(), level);
			if (mechaLevelConfig.HasValue)
			{
				MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
				mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(mechaData.GetModelId(), level - 1);
				if (mechaLevelConfig.HasValue)
				{
					MechaLevel valueOrDefault2 = mechaLevelConfig.GetValueOrDefault();
					foreach (ConfigPropValue item in valueOrDefault.GrowthPropIter())
					{
						ConfigPropValue current = item;
						int id = current.Id;
						float value = current.Value;
						float num = float.NaN;
						foreach (ConfigPropValue item2 in valueOrDefault2.GrowthPropIter())
						{
							ConfigPropValue current2 = item2;
							if (current2.Id == id)
							{
								num = current2.Value;
								break;
							}
						}
						if (float.IsNaN(num) || !FMath.IsNearlyEqual(value, num, 1E-08f))
						{
							Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(id);
							if (propertyIndexInfo.HasValue)
							{
								PropertyIndex valueOrDefault3 = propertyIndexInfo.GetValueOrDefault();
								int convertToWhiteId = valueOrDefault3.ConvertToWhiteId;
								hashSet.Add((convertToWhiteId != 0) ? convertToWhiteId : id);
							}
						}
					}
				}
			}
		}
		IReadOnlyList<MechaAttrDisplayInfo> allMechaAttrDisplayInfoList = MechaSystemConfig.Instance.GetAllMechaAttrDisplayInfoList(shouldSort: false);
		List<MechaAttrDisplayInfo> list = new List<MechaAttrDisplayInfo>();
		foreach (MechaAttrDisplayInfo item3 in allMechaAttrDisplayInfoList)
		{
			MechaAttrDisplayInfo current3 = item3;
			if (current3.DisplayInAttrTabView)
			{
				list.Add(current3);
			}
			else
			{
				if (level <= 1)
				{
					continue;
				}
				int level2 = level - 1;
				int attrId = current3.AttrId;
				if (!current3.IsBattleAttr)
				{
					if (MechaSystemConfig.Instance.GetMechaAttrConfig(attrId).HasValue)
					{
						EMechaAttrType attrType = (EMechaAttrType)attrId;
						int showAttrValueByLevel = mechaData.GetShowAttrValueByLevel(attrType, level2);
						int showAttrValueByLevel2 = mechaData.GetShowAttrValueByLevel(attrType, level);
						if (showAttrValueByLevel != showAttrValueByLevel2)
						{
							list.Add(current3);
						}
					}
				}
				else if (hashSet.Contains(attrId))
				{
					list.Add(current3);
				}
			}
		}
		list.Sort(MechaSystemConfig.MechaAttrDisplayInfoForAttrTabViewComparison);
		return list;
	}

	public List<IAttributeInfo> GetLevelUpAttributeDataList(int modelId, int fromLevel, int toLevel)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0148: Unknown result type (might be due to invalid IL or missing references)
		//IL_0157: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		List<IAttributeInfo> list = new List<IAttributeInfo>();
		MechaBaseData mechaData = GetMechaData(modelId);
		foreach (MechaAttrDisplayInfo allMechaAttrDisplayInfo in MechaSystemConfig.Instance.GetAllMechaAttrDisplayInfoList(shouldSort: true))
		{
			MechaAttrDisplayInfo current = allMechaAttrDisplayInfo;
			int attrId = current.AttrId;
			if (!current.IsBattleAttr)
			{
				Nullable mechaAttrConfig = MechaSystemConfig.Instance.GetMechaAttrConfig(attrId);
				if (mechaAttrConfig.HasValue)
				{
					MechaAttr valueOrDefault = mechaAttrConfig.GetValueOrDefault();
					EMechaAttrType attrType = (EMechaAttrType)attrId;
					int showAttrValueByLevel = mechaData.GetShowAttrValueByLevel(attrType, fromLevel);
					int showAttrValueByLevel2 = mechaData.GetShowAttrValueByLevel(attrType, toLevel);
					if (showAttrValueByLevel != showAttrValueByLevel2)
					{
						list.Add(new AttributeInfo
						{
							Name = valueOrDefault.Name,
							IconPath = valueOrDefault.Icon,
							ShowArrow = true,
							PreText = MechaAttrDisplayData.GetMechaAttrValueString(valueOrDefault, showAttrValueByLevel),
							CurText = MechaAttrDisplayData.GetMechaAttrValueString(valueOrDefault, showAttrValueByLevel2)
						});
					}
				}
				continue;
			}
			Nullable propertyIndexInfo = PropertyIndexConfig.Instance.GetPropertyIndexInfo(attrId);
			if (propertyIndexInfo.HasValue)
			{
				PropertyIndex valueOrDefault2 = propertyIndexInfo.GetValueOrDefault();
				MechaAttributeData attributeData = mechaData.GetAttributeData();
				int attrValueByLevel = attributeData.GetAttrValueByLevel(fromLevel, attrId);
				int attrValueByLevel2 = attributeData.GetAttrValueByLevel(toLevel, attrId);
				if (attrValueByLevel != attrValueByLevel2)
				{
					list.Add(new AttributeInfo
					{
						Name = valueOrDefault2.Name,
						IconPath = valueOrDefault2.Icon,
						ShowArrow = true,
						PreText = MechaAttrDisplayData.GetBattleAttrValueString(valueOrDefault2, attrValueByLevel),
						CurText = MechaAttrDisplayData.GetBattleAttrValueString(valueOrDefault2, attrValueByLevel2)
					});
				}
			}
		}
		return list;
	}

	public MechaBaseData GetMechaData(int modelId)
	{
		if (MechaSystemUtil.IsTrialMechaId(modelId))
		{
			if (!MechaTrialDataMap.TryGetValue(modelId, out MechaTrialData value))
			{
				value = new MechaTrialData(modelId);
				value.RefreshFromConfig();
				MechaTrialDataMap[modelId] = value;
			}
			return value;
		}
		if (MechaDataMap.TryGetValue(modelId, out MechaInstanceData value2))
		{
			return value2;
		}
		if (!MechaPreviewDataMap.TryGetValue(modelId, out MechaPreviewData value3))
		{
			value3 = new MechaPreviewData(modelId);
			value3.RefreshFromConfig();
			MechaPreviewDataMap[modelId] = value3;
		}
		else
		{
			value3.RefreshAttrIfWorldLevelChanged();
		}
		return value3;
	}

	public MechaBaseData? GetMechaDataByEntityRoleId(int entityRoleId)
	{
		if (!MechaSystemUtil.TryGetMechaIdByEntityRoleId(entityRoleId, out var mechaId))
		{
			return null;
		}
		return GetMechaData(mechaId);
	}

	public bool IsMechaOwned(int modelId)
	{
		return MechaDataMap.ContainsKey(modelId);
	}

	public IEnumerable<int> GetOwnedMechaIds()
	{
		return MechaDataMap.Keys;
	}

	private MechaInstanceData? GetOwnedMechaData(int modelId)
	{
		if (!MechaDataMap.TryGetValue(modelId, out MechaInstanceData value))
		{
			return null;
		}
		return value;
	}

	private MechaInstanceData GetOrCreateOwnedMechaData(int modelId)
	{
		if (!MechaDataMap.TryGetValue(modelId, out MechaInstanceData value))
		{
			value = new MechaInstanceData(modelId);
			if (MechaPreviewDataMap.TryGetValue(modelId, out MechaPreviewData value2))
			{
				value.GetSuitData().CopyFrom(value2.GetSuitData());
				MechaPreviewDataMap.Remove(modelId);
			}
			MechaDataMap[modelId] = value;
		}
		return value;
	}

	public int GetCurrentSceneId()
	{
		return GetStorage()?.Get(1) ?? 10001;
	}

	public void SetCurrentSceneId(int sceneId)
	{
		GetStorage()?.Set(1, sceneId);
	}

	public ServerStorageMap? GetStorage()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)109) as ServerStorageMap;
	}

	public bool HasDiyItemRedDot(int itemId)
	{
		return GetStorage()?.Has(itemId) ?? false;
	}

	public bool HasDiyItemRedDot(IEnumerable<int>? itemIds)
	{
		ServerStorageMap storage = GetStorage();
		if (storage == null || itemIds == null)
		{
			return false;
		}
		foreach (int itemId in itemIds)
		{
			if (storage.Has(itemId))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyDiyItemRedDot()
	{
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			return false;
		}
		return storage.Size() > (storage.Has(1) ? 1 : 0);
	}

	public void MarkDiyItemViewed(int itemId)
	{
		ServerStorageMap storage = GetStorage();
		if (storage != null && storage.Has(itemId))
		{
			storage.Delete(itemId);
			EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	public void MarkDiyItemsViewed(IEnumerable<int>? itemIds)
	{
		ServerStorageMap storage = GetStorage();
		if (storage == null || itemIds == null)
		{
			return;
		}
		bool flag = false;
		foreach (int itemId in itemIds)
		{
			if (storage.Has(itemId))
			{
				storage.Delete(itemId);
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	public void MarkSuitItemsViewed(MechaSuitData? suitData)
	{
		if (suitData == null)
		{
			return;
		}
		List<int> list = new List<int>();
		int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
		for (int i = 1; i <= 5; i++)
		{
			int partId = suitData.GetPartId(i);
			if (partId == 0)
			{
				continue;
			}
			list.Add(partId);
			MechaPartPaintData partPaint = suitData.GetPartPaint(partId);
			if (partPaint == null || !MechaSystemUtil.HasAppliedPartPaint(suitData, partId))
			{
				continue;
			}
			int chromaId = partPaint.GetChromaId();
			if (chromaId != 0)
			{
				list.Add(chromaId);
				continue;
			}
			int[] zoneColors = partPaint.GetZoneColors();
			int num = Math.Min(zoneColors.Length, dyeZoneCount);
			for (int j = 0; j < num; j++)
			{
				if (zoneColors[j] != 0)
				{
					list.Add(zoneColors[j]);
				}
			}
		}
		MarkDiyItemsViewed(list);
	}

	public bool HasAnyMechaDiyRedDot()
	{
		if (!HasAnyDiyItemRedDot())
		{
			return false;
		}
		List<int> modelOwned = DiyData.GetModelOwned();
		for (int i = 0; i < modelOwned.Count; i++)
		{
			if (HasDiyTabRedDot(modelOwned[i]))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasPartTypeRedDot(int modelId, int partTypeId)
	{
		if (!HasPartTypePartRedDot(modelId, partTypeId))
		{
			return HasPartTypePaintRedDot(modelId, partTypeId);
		}
		return true;
	}

	public bool HasPartTypePartRedDot(int modelId, int partTypeId)
	{
		return CollectPartRedDots(modelId, partTypeId, null);
	}

	public bool HasPartTypePaintRedDot(int modelId, int partTypeId, int overridePartId = 0)
	{
		return CollectPaintRedDots(modelId, partTypeId, null, overridePartId);
	}

	public List<int> MarkPartTypePartRedDotViewed(int modelId, int partTypeId)
	{
		List<int> list = new List<int>();
		if (CollectPartRedDots(modelId, partTypeId, list))
		{
			MarkDiyItemsViewed(list);
		}
		return list;
	}

	public List<int> MarkPartTypePaintRedDotViewed(int modelId, int partTypeId, int overridePartId = 0)
	{
		List<int> list = new List<int>();
		if (CollectPaintRedDots(modelId, partTypeId, list, overridePartId))
		{
			MarkDiyItemsViewed(list);
		}
		return list;
	}

	private bool CollectPartRedDots(int modelId, int partTypeId, List<int>? result)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageMap storage = GetStorage();
		IReadOnlyList<MechaPart> partConfigListByPartType = MechaSystemConfig.Instance.GetPartConfigListByPartType(partTypeId);
		if (storage == null || partConfigListByPartType == null)
		{
			return false;
		}
		bool result2 = false;
		int defaultPartId = MechaSystemConfig.Instance.GetDefaultPartId(modelId, partTypeId);
		for (int i = 0; i < partConfigListByPartType.Count; i++)
		{
			MechaPart partConfig = partConfigListByPartType[i];
			if (partConfig.Id != defaultPartId && storage.Has(partConfig.Id) && MechaSystemUtil.IsPartMatchModel(modelId, partConfig))
			{
				result2 = true;
				if (result == null)
				{
					return true;
				}
				result.Add(partConfig.Id);
			}
		}
		return result2;
	}

	private bool CollectPaintRedDots(int modelId, int partTypeId, List<int>? result, int overridePartId = 0)
	{
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			return false;
		}
		int num = ((overridePartId > 0) ? overridePartId : GetMechaData(modelId).GetSuitData().GetPartId(partTypeId));
		if (num <= 0 || !DiyData.IsPartOwned(num))
		{
			return false;
		}
		Nullable partConfig = MechaSystemConfig.Instance.GetPartConfig(num);
		if (!partConfig.HasValue)
		{
			return false;
		}
		bool result2 = false;
		if (MechaSystemUtil.CanDyePart(modelId, partConfig))
		{
			int dyeZoneCount = MechaSystemUtil.GetDyeZoneCount();
			for (int i = 1; i <= dyeZoneCount; i++)
			{
				IReadOnlyList<MechaDyeColor> dyeColorConfigList = MechaSystemConfig.Instance.GetDyeColorConfigList(partTypeId, i);
				for (int j = 0; j < (dyeColorConfigList?.Count ?? 0); j++)
				{
					MechaDyeColor val = dyeColorConfigList[j];
					int id = val.Id;
					if (!MechaSystemConfig.Instance.IsAnyPartDefaultDyeColor(id) && storage.Has(id) && MechaSystemUtil.IsDyeColorAvailable(modelId, partConfig.Value, i, id))
					{
						result2 = true;
						if (result == null)
						{
							return true;
						}
						result.Add(id);
					}
				}
			}
		}
		if (MechaSystemUtil.CanChromaPart(modelId, partConfig))
		{
			IReadOnlyList<MechaChroma> chromaConfigList = MechaSystemConfig.Instance.GetChromaConfigList();
			for (int k = 0; k < (chromaConfigList?.Count ?? 0); k++)
			{
				MechaChroma val2 = chromaConfigList[k];
				int id2 = val2.Id;
				if (!MechaSystemConfig.Instance.IsAnyPartDefaultChroma(id2) && storage.Has(id2) && MechaSystemUtil.IsChromaAvailable(modelId, partConfig.Value, id2))
				{
					result2 = true;
					if (result == null)
					{
						return true;
					}
					result.Add(id2);
				}
			}
		}
		return result2;
	}

	private void MarkDiyItemsRedDot(IEnumerable<int>? itemAdded)
	{
		ServerStorageMap storage = GetStorage();
		if (storage == null || itemAdded == null)
		{
			return;
		}
		foreach (int item in itemAdded)
		{
			storage.Set(item, 1);
		}
	}

	public MechaInstanceData RefreshMechaGrowth(int modelId, int level, IDictionary<int, int>? skillLevels, IEnumerable<MechaLevelPropPb>? levelsProp, IReadOnlyList<int> freeStuntSlots, IReadOnlyList<int> dynamicStunts, IReadOnlyList<int> unlockedFreeStunts, IReadOnlyList<int> unlockedDynamicStunts)
	{
		MechaInstanceData orCreateOwnedMechaData = GetOrCreateOwnedMechaData(modelId);
		orCreateOwnedMechaData.RefreshGrowth(level, skillLevels);
		RefreshSkillModelIdMap(modelId);
		if (levelsProp != null)
		{
			foreach (MechaLevelPropPb item in levelsProp)
			{
				orCreateOwnedMechaData.RefreshLevelAttr(item.Level, (IEnumerable<ArrayIntInt>?)item.BaseProp, (IEnumerable<ArrayIntInt>?)item.AddProp);
			}
		}
		orCreateOwnedMechaData.RefreshFreeStuntWheelSlots(freeStuntSlots);
		orCreateOwnedMechaData.RefreshDynamicStuntMap(dynamicStunts);
		RefreshUnlockedStunts(unlockedFreeStunts, unlockedDynamicStunts);
		return orCreateOwnedMechaData;
	}

	public void RefreshMechaLevelUp(int modelId, int level, IEnumerable<ArrayIntInt>? basePropList, IEnumerable<ArrayIntInt>? addPropList)
	{
		GetOwnedMechaData(modelId)?.RefreshLevelUp(level, basePropList, addPropList);
	}

	public void RefreshMechaSkillUp(int modelId, int skillId, int level)
	{
		GetOwnedMechaData(modelId)?.RefreshSkillUp(skillId, level);
	}

	public void RefreshMechaSuit(int modelId, IReadOnlyList<int>? parts, IEnumerable<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)>? partPaints)
	{
		Dictionary<int, (IReadOnlyList<int>, int)> dictionary = new Dictionary<int, (IReadOnlyList<int>, int)>();
		if (partPaints != null)
		{
			foreach (var partPaint in partPaints)
			{
				dictionary[partPaint.PartId] = (partPaint.ZoneColors, partPaint.ChromaId);
			}
		}
		MechaSuitData suitData = GetMechaData(modelId).GetSuitData();
		suitData.Clear();
		for (int i = 1; i <= 5; i++)
		{
			int num = ((parts != null && i - 1 < parts.Count) ? parts[i - 1] : 0);
			if (!dictionary.TryGetValue(num, out var value))
			{
				value = default;
			}
			suitData.SetAppearance(i, num, value.Item2, value.Item1);
		}
		RestoreUnequippedPaints(suitData, dictionary);
		foreach (MechaTrialData value2 in MechaTrialDataMap.Values)
		{
			if (value2.GetModelId() == modelId)
			{
				value2.RefreshSuit();
			}
		}
	}

	private static void RestoreUnequippedPaints(MechaSuitData suitData, Dictionary<int, (IReadOnlyList<int>? ZoneColors, int ChromaId)> paintMap)
	{
		int[] parts = suitData.GetParts();
		foreach (KeyValuePair<int, (IReadOnlyList<int>, int)> item3 in paintMap)
		{
			if (Array.IndexOf(parts, item3.Key) >= 0)
			{
				continue;
			}
			int item = item3.Value.Item2;
			IReadOnlyList<int> item2 = item3.Value.Item1;
			if (item != 0 || item2 != null)
			{
				MechaPartPaintData orCreatePartPaint = suitData.GetOrCreatePartPaint(item3.Key);
				if (item != 0)
				{
					orCreatePartPaint.SetChromaId(item);
				}
				else
				{
					orCreatePartPaint.SetZoneColors(item2);
				}
			}
		}
	}

	public void RefreshDiyOwned(int modelEquipped, IEnumerable<int>? modelOwned, IEnumerable<int>? partOwned, IEnumerable<int>? dyeColorOwned, IEnumerable<int>? chromaOwned)
	{
		DiyData.SetModelEquipped(modelEquipped);
		DiyData.RefreshOwned(modelOwned, partOwned, dyeColorOwned, chromaOwned);
	}

	public void RefreshModelEquipped(int modelEquipped)
	{
		DiyData.SetModelEquipped(modelEquipped);
	}

	public void AddDiyOwned(IEnumerable<int>? modelAdded, IEnumerable<int>? partAdded, IEnumerable<int>? dyeColorAdded, IEnumerable<int>? chromaAdded)
	{
		DiyData.AddOwned(modelAdded, partAdded, dyeColorAdded, chromaAdded);
		MarkDiyItemsRedDot(partAdded);
		MarkDiyItemsRedDot(dyeColorAdded);
		MarkDiyItemsRedDot(chromaAdded);
		EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	public void RefreshDiySceneUnlocked(IEnumerable<int>? sceneUnlocked)
	{
		DiyData.RefreshSceneUnlocked(sceneUnlocked);
	}

	public void AddDiySceneUnlocked(IEnumerable<int>? sceneAdded)
	{
		DiyData.AddSceneUnlocked(sceneAdded);
		MarkDiyItemsRedDot(sceneAdded);
		EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	public bool HasNewSceneRedDot()
	{
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			return false;
		}
		foreach (int item in DiyData.GetSceneUnlocked())
		{
			if (storage.Has(item))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> MarkSceneUnlockViewed()
	{
		List<int> list = new List<int>();
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			return list;
		}
		foreach (int item in DiyData.GetSceneUnlocked())
		{
			if (storage.Has(item))
			{
				storage.Delete(item);
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			EventSystem.Instance.Emit(EEventName.MechaDiyRedDotChanged);
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
		return list;
	}

	public MechaPresetPlanData RefreshPresetPlan(int planId, string name, int modelId, IReadOnlyList<(int PartId, IReadOnlyList<int>? ZoneColors, int ChromaId)>? parts)
	{
		MechaPresetPlanData orCreatePresetPlan = DiyData.GetOrCreatePresetPlan(planId, modelId);
		orCreatePresetPlan.SetName(name);
		MechaSuitData suitData = orCreatePresetPlan.GetSuitData();
		suitData.Clear();
		if (parts == null)
		{
			return orCreatePresetPlan;
		}
		int num = Math.Min(parts.Count, 5);
		for (int i = 1; i <= num; i++)
		{
			(int, IReadOnlyList<int>, int) tuple = parts[i - 1];
			suitData.SetAppearance(i, tuple.Item1, tuple.Item3, tuple.Item2);
		}
		return orCreatePresetPlan;
	}

	public List<UiDynamicTab> GetMechaTabListByMode(EMechaSystemMode mode)
	{
		List<UiDynamicTab> mechaTabList = GetMechaTabList();
		HashSet<EUiTabViewName> tabs = MechaSystemDefine.MechaSystemModeUiParam?.GetValueOrDefault(mode)?.Tabs;
		if (tabs == null)
		{
			return mechaTabList;
		}
		return mechaTabList.FindAll((UiDynamicTab tab) => tabs.Contains((EUiTabViewName)tab.ChildViewName));
	}

	private List<UiDynamicTab> GetMechaTabList()
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.MechaRootView);
		List<UiDynamicTab> list = new List<UiDynamicTab>();
		for (int i = 0; i < viewTabList.Count; i++)
		{
			UiDynamicTab item = viewTabList[i];
			if (FunctionModel.Instance.IsOpen(item.FunctionId))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public IReadOnlyList<TItem> GetLevelRewardList(int modelId, int level)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		RewardConfig instance = RewardConfig.Instance;
		Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(modelId, level);
		if (mechaLevelConfig.HasValue)
		{
			MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
			int rewardId = valueOrDefault.RewardId;
			if (rewardId != 0)
			{
				Nullable dropPackage = instance.GetDropPackage(rewardId);
				if (dropPackage.HasValue)
				{
					DropPackage valueOrDefault2 = dropPackage.GetValueOrDefault();
					List<TItem> list = new List<TItem>();
					Dictionary<int, TItem> dictionary = new Dictionary<int, TItem>();
					foreach (DicIntInt item in valueOrDefault2.DropPreviewIter())
					{
						DicIntInt current = item;
						int key = current.Key;
						int value = current.Value;
						if (!dictionary.TryGetValue(key, out var value2))
						{
							value2 = (dictionary[key] = new TItem
							{
								ItemData = new InventoryDefine.GetItemData(key, 0),
								Count = value
							});
						}
						else
						{
							value2.Count += value;
							dictionary[key] = value2;
						}
					}
					foreach (KeyValuePair<int, TItem> item2 in dictionary)
					{
						list.Add(item2.Value);
					}
					list.Sort(RewardListItemComparison);
					return list;
				}
			}
			return Array.Empty<TItem>();
		}
		return Array.Empty<TItem>();
	}

	public IReadOnlyList<TItem> GetAllRewardList(int modelId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		RewardConfig instance = RewardConfig.Instance;
		IReadOnlyList<MechaLevel>? obj = MechaSystemConfig.Instance.GetMechaLevelConfigList(modelId) ?? Array.Empty<MechaLevel>();
		List<TItem> list = new List<TItem>();
		Dictionary<int, TItem> dictionary = new Dictionary<int, TItem>();
		foreach (MechaLevel item in obj)
		{
			MechaLevel current = item;
			int rewardId = current.RewardId;
			if (rewardId == 0)
			{
				continue;
			}
			Nullable dropPackage = instance.GetDropPackage(rewardId);
			if (!dropPackage.HasValue)
			{
				continue;
			}
			DropPackage valueOrDefault = dropPackage.GetValueOrDefault();
			foreach (DicIntInt item2 in valueOrDefault.DropPreviewIter())
			{
				DicIntInt current2 = item2;
				int key = current2.Key;
				int value = current2.Value;
				if (!dictionary.TryGetValue(key, out var value2))
				{
					value2 = (dictionary[key] = new TItem
					{
						ItemData = new InventoryDefine.GetItemData(key, 0),
						Count = value
					});
				}
				else
				{
					value2.Count += value;
					dictionary[key] = value2;
				}
			}
		}
		foreach (KeyValuePair<int, TItem> item3 in dictionary)
		{
			list.Add(item3.Value);
		}
		list.Sort(RewardListItemComparison);
		return list;
	}

	public static int RewardListItemComparison(TItem x, TItem y)
	{
		int itemId = x.ItemData.ItemId;
		int itemId2 = y.ItemData.ItemId;
		ItemConfig? itemConfigData = InventoryConfig.Instance.GetItemConfigData(itemId);
		ItemConfig itemConfigData2 = InventoryConfig.Instance.GetItemConfigData(itemId2);
		int num = itemConfigData?.QualityId ?? 0;
		int num2 = itemConfigData2?.QualityId ?? 0;
		if (num != num2)
		{
			return num2 - num;
		}
		return itemId - itemId2;
	}

	public bool GetSkillRecommendSwitch()
	{
		bool valueOrDefault = SkillRecommendSwitch == true;
		if (!SkillRecommendSwitch.HasValue)
		{
			valueOrDefault = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MechaSkillRecommendSwitch, defaultValue: true);
			SkillRecommendSwitch = valueOrDefault;
		}
		return SkillRecommendSwitch.Value;
	}

	public void SetSkillRecommendSwitch(bool on)
	{
		SkillRecommendSwitch = on;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MechaSkillRecommendSwitch, on);
	}

	public bool GetSkillBriefDescriptionSwitch()
	{
		bool valueOrDefault = SkillBriefDescriptionSwitch == true;
		if (!SkillBriefDescriptionSwitch.HasValue)
		{
			valueOrDefault = LocalStorage.GetPlayer(ELocalStoragePlayerKey.MechaSkillBriefDescriptionSwitch, defaultValue: false);
			SkillBriefDescriptionSwitch = valueOrDefault;
		}
		return SkillBriefDescriptionSwitch.Value;
	}

	public void SetSkillBriefDescriptionSwitch(bool on)
	{
		SkillBriefDescriptionSwitch = on;
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.MechaSkillBriefDescriptionSwitch, on);
	}

	public int GetMechaSkillLevel(int modelId, int skillId)
	{
		return GetMechaData(modelId).GetSkillData().GetSkillLevel(skillId);
	}

	public bool IsMechaSkillUpgradeConditionSatisfied(int modelId, SkillLevel targetLevelConfig, out int requiredLevel)
	{
		if (MechaSystemConfig.Instance.TryGetMechaSkillRequiredLevel(targetLevelConfig.Condition, out requiredLevel))
		{
			return GetMechaLevel(modelId) >= requiredLevel;
		}
		return false;
	}

	public bool IsMechaSkillConsumeSatisfied(SkillLevel targetLevelConfig)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		foreach (DicIntInt item in targetLevelConfig.ConsumeIter())
		{
			DicIntInt current = item;
			if (InventoryModel.Instance.GetItemCountByConfigId(current.Key) < current.Value)
			{
				return false;
			}
		}
		return true;
	}

	public IEnumerable<int> GetMechaUpgradeableSkillIds(int modelId)
	{
		MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
		if (ownedMechaData == null || ownedMechaData.IsTrialMecha())
		{
			yield break;
		}
		IReadOnlyList<Skill> skillList = MechaSystemConfig.Instance.GetMechaSkillList(modelId);
		if (skillList == null)
		{
			yield break;
		}
		for (int index = 0; index < Math.Min(6, skillList.Count); index++)
		{
			Skill val = skillList[index];
			if (val.MaxSkillLevel > 1)
			{
				yield return val.Id;
			}
		}
	}

	public bool CanMechaSkillUp(int modelId, int skillId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		if (!NoLinq.Contains<int>(GetMechaUpgradeableSkillIds(modelId), skillId))
		{
			return false;
		}
		Nullable mechaSkillConfig = MechaSystemConfig.Instance.GetMechaSkillConfig(skillId);
		if (mechaSkillConfig.HasValue)
		{
			Skill valueOrDefault = mechaSkillConfig.GetValueOrDefault();
			int mechaSkillLevel = GetMechaSkillLevel(modelId, skillId);
			if (mechaSkillLevel < valueOrDefault.MaxSkillLevel)
			{
				Nullable mechaSkillLevelConfig = MechaSystemConfig.Instance.GetMechaSkillLevelConfig(valueOrDefault.SkillLevelGroupId, mechaSkillLevel + 1);
				if (mechaSkillLevelConfig.HasValue)
				{
					SkillLevel valueOrDefault2 = mechaSkillLevelConfig.GetValueOrDefault();
					if (IsMechaSkillUpgradeConditionSatisfied(modelId, valueOrDefault2, out var _))
					{
						return IsMechaSkillConsumeSatisfied(valueOrDefault2);
					}
				}
			}
			return false;
		}
		return false;
	}

	private void RefreshSkillModelIdMap(int modelId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		int mechaSkillGroupId = MechaSystemConfig.Instance.GetMechaSkillGroupId(modelId);
		IReadOnlyList<Skill> skillList = RoleSkillConfig.Instance.GetSkillList(mechaSkillGroupId);
		if (skillList == null)
		{
			return;
		}
		foreach (Skill item in skillList)
		{
			Skill current = item;
			SkillModelIdMap[current.Id] = modelId;
		}
	}

	public int GetMechaSkillModelId(int skillId)
	{
		return SkillModelIdMap.GetValueOrDefault(skillId, 0);
	}

	public bool HasMechaSkillItemRedDot(int skillId)
	{
		int mechaSkillModelId = GetMechaSkillModelId(skillId);
		if (mechaSkillModelId <= 0)
		{
			foreach (int ownedMechaId in GetOwnedMechaIds())
			{
				RefreshSkillModelIdMap(ownedMechaId);
			}
			mechaSkillModelId = GetMechaSkillModelId(skillId);
		}
		if (CanCheckMechaDevelopRedDot(mechaSkillModelId))
		{
			return CanMechaSkillUp(mechaSkillModelId, skillId);
		}
		return false;
	}

	public bool RefreshFreeStuntWheelSlots(int modelId, IReadOnlyList<int> freeStuntSlots)
	{
		MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
		if (ownedMechaData != null)
		{
			ownedMechaData.RefreshFreeStuntWheelSlots(freeStuntSlots);
			return true;
		}
		return false;
	}

	public bool IsFreeStuntUnlocked(int freeStuntId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(freeStuntId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
			if (valueOrDefault.SkillType == 9 && NoLinq.Contains<int>(valueOrDefault.GetRouletteTypeArray(), 6))
			{
				return UnlockedFreeStunts.Contains(freeStuntId);
			}
		}
		return false;
	}

	public Nullable GetUnlockedFreeStuntConfig(int freeStuntId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		Nullable exploreConfigById = RouletteConfig.Instance.GetExploreConfigById(freeStuntId);
		if (exploreConfigById.HasValue)
		{
			ExploreTools valueOrDefault = exploreConfigById.GetValueOrDefault();
			if (valueOrDefault.SkillType == 9 && NoLinq.Contains<int>(valueOrDefault.GetRouletteTypeArray(), 6) && UnlockedFreeStunts.Contains(freeStuntId))
			{
				return valueOrDefault;
			}
		}
		return null;
	}

	public void AddUnlockedFreeStunts(IReadOnlyList<int> stuntIds)
	{
		UnlockedFreeStunts.UnionWith(stuntIds);
	}

	public bool RefreshDynamicStuntMap(int modelId, IReadOnlyList<int> dynamicStunts)
	{
		MechaInstanceData ownedMechaData = GetOwnedMechaData(modelId);
		if (ownedMechaData != null)
		{
			ownedMechaData.RefreshDynamicStuntMap(dynamicStunts);
			return true;
		}
		return false;
	}

	public bool IsDynamicStuntUnlocked(int dynamicStuntId)
	{
		if (MechaSystemConfig.Instance.GetDynamicStuntConfig(dynamicStuntId).HasValue)
		{
			return UnlockedDynamicStunts.Contains(dynamicStuntId);
		}
		return false;
	}

	public void AddUnlockedDynamicStunts(IReadOnlyList<int> stuntIds)
	{
		UnlockedDynamicStunts.UnionWith(stuntIds);
	}

	private void RefreshUnlockedStunts(IReadOnlyList<int> unlockedFreeStunts, IReadOnlyList<int> unlockedDynamicStunts)
	{
		UnlockedFreeStunts.Clear();
		foreach (int unlockedFreeStunt in unlockedFreeStunts)
		{
			UnlockedFreeStunts.Add(unlockedFreeStunt);
		}
		UnlockedDynamicStunts.Clear();
		foreach (int unlockedDynamicStunt in unlockedDynamicStunts)
		{
			UnlockedDynamicStunts.Add(unlockedDynamicStunt);
		}
	}

	public IEnumerable<int> GetUnlockedStuntIds(EMechaStuntType stuntType)
	{
		return stuntType switch
		{
			EMechaStuntType.FreeStunt => (IEnumerable<int>)UnlockedFreeStunts, 
			EMechaStuntType.DynamicStunt => UnlockedDynamicStunts, 
			_ => Array.Empty<int>(), 
		};
	}

	private bool IsStuntUnlocked(EMechaStuntType stuntType, int stuntId)
	{
		return stuntType switch
		{
			EMechaStuntType.FreeStunt => IsFreeStuntUnlocked(stuntId), 
			EMechaStuntType.DynamicStunt => IsDynamicStuntUnlocked(stuntId), 
			_ => false, 
		};
	}

	public List<int> GetFreeStuntRouletteIdList(int modelId)
	{
		return GetMechaData(modelId).GetStuntData().GetRouletteIdList();
	}

	public List<int> GetEquippedMechaFreeStuntRouletteIdList()
	{
		int modelEquipped = DiyData.GetModelEquipped();
		return GetFreeStuntRouletteIdList(modelEquipped);
	}

	public bool HasStuntRedDot(EMechaStuntType stuntType, int stuntId)
	{
		if (IsStuntUnlocked(stuntType, stuntId) && IsStuntStorageInitialized)
		{
			return GetStorage()?.Has(stuntId) ?? false;
		}
		return false;
	}

	public bool HasStuntTypeRedDot(int modelId, EMechaStuntType stuntType)
	{
		if (!CanCheckMechaDevelopRedDot(modelId))
		{
			return false;
		}
		foreach (int mechaStuntId in MechaSystemConfig.Instance.GetMechaStuntIds(modelId, stuntType))
		{
			if (HasStuntRedDot(stuntType, mechaStuntId))
			{
				return true;
			}
		}
		return false;
	}

	public void MarkStuntsRedDot(IReadOnlyList<int> stuntIds)
	{
		ServerStorageMap serverStorageMap = (IsStuntStorageInitialized ? GetStorage() : null);
		if (serverStorageMap == null)
		{
			PendingStuntRedDotIds.UnionWith(stuntIds);
			if (IsStuntStorageInitialized && stuntIds.Count > 0)
			{
				Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲特技红点存储不可用，保留待写入标记", default(ReadOnlySpan<(string, object)>));
			}
			return;
		}
		foreach (int stuntId in stuntIds)
		{
			serverStorageMap.Set(stuntId, 1);
		}
	}

	public void MarkStuntViewed(EMechaStuntType stuntType, int stuntId)
	{
		if (IsStuntStorageInitialized && IsStuntUnlocked(stuntType, stuntId))
		{
			ServerStorageMap storage = GetStorage();
			if (storage != null && storage.Has(stuntId))
			{
				storage.Delete(stuntId);
				EventSystem.Instance.Emit(EEventName.MechaStuntViewed, stuntType, stuntId);
				EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
			}
		}
	}

	public void MarkEquippedStuntsViewed(EMechaStuntType stuntType, int mechaId)
	{
		if (!IsStuntStorageInitialized)
		{
			return;
		}
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			return;
		}
		MechaInstanceData ownedMechaData = GetOwnedMechaData(mechaId);
		if (ownedMechaData == null)
		{
			return;
		}
		MechaStuntData stuntData = ownedMechaData.GetStuntData();
		IReadOnlyList<int> readOnlyList = stuntType switch
		{
			EMechaStuntType.FreeStunt => stuntData.GetEquippedFreeStuntList(), 
			EMechaStuntType.DynamicStunt => stuntData.GetEquippedDynamicStuntList(), 
			_ => Array.Empty<int>(), 
		};
		int num = 0;
		foreach (int item in readOnlyList)
		{
			if (IsStuntUnlocked(stuntType, item) && storage.Has(item))
			{
				storage.Delete(item);
				num++;
				EventSystem.Instance.Emit(EEventName.MechaStuntViewed, stuntType, item);
			}
		}
		if (num != 0)
		{
			EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
		}
	}

	public void OnStuntStorageInitialized()
	{
		IsStuntStorageInitialized = true;
		if (PendingStuntRedDotIds.Count == 0)
		{
			return;
		}
		ServerStorageMap storage = GetStorage();
		if (storage == null)
		{
			Log.Instance.Error((ELogModule)357, (ELogAuthor)98, "机甲特技红点存储不可用，保留待写入标记", default(ReadOnlySpan<(string, object)>));
			return;
		}
		foreach (int pendingStuntRedDotId in PendingStuntRedDotIds)
		{
			storage.Set(pendingStuntRedDotId, 1);
		}
		PendingStuntRedDotIds.Clear();
		EventSystem.Instance.Emit(EEventName.MechaPendingStuntRedDotUpdated);
		EventSystem.Instance.Emit(EEventName.VehicleRedDotChanged);
	}

	public static MechaSystemModel GetOrCreateInstance()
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
		_Instance = new MechaSystemModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MechaSystemModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
