using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.NewWorld.SceneItem;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Fishing;

[Model(0)]
public class FishingModel : ModelBase
{
	public int FishingReputationItemId;

	public int FishingShipFixItem;

	public int FishingShipFixCost;

	public Dictionary<int, List<IFishingTechNode>> NormalTechNodeMap = new Dictionary<int, List<IFishingTechNode>>();

	public Dictionary<int, List<IFishingTechNode>> RoleTechNodeMap = new Dictionary<int, List<IFishingTechNode>>();

	private FishingLevelUpData? LastFishingLevelUpDataInternal;

	public int FishingSlotCountTech;

	public int FishingBagRedPercentage;

	private Dictionary<int, Dictionary<int, DockyardCageData>> CageDataMapMap = new Dictionary<int, Dictionary<int, DockyardCageData>>();

	private Dictionary<int, Dictionary<int, DockyardItemBlockOriginalData>> InteractDataMapMap = new Dictionary<int, Dictionary<int, DockyardItemBlockOriginalData>>();

	private Dictionary<int, FishingPointData> FishingPointDataPbEntityIdMap = new Dictionary<int, FishingPointData>();

	private Dictionary<int, HashSet<int>> FishingPointSceneId2PbEntityId = new Dictionary<int, HashSet<int>>();

	private Dictionary<int, int> FishingPointId2EntityId = new Dictionary<int, int>();

	private int TempFishingPointLimit;

	private Dictionary<long, TempFishingPointData> TempFishingPointDataMap = new Dictionary<long, TempFishingPointData>();

	private Dictionary<int, FishingTechInfo> FishingTechDataMap = new Dictionary<int, FishingTechInfo>();

	private HashSet<int> NeedCheckEffectType = new HashSet<int>(new int[2] { 11, 10 });

	public Dictionary<int, HashSet<int>> EffectType2TechIdsMap = new Dictionary<int, HashSet<int>>();

	private int DockIdInternal;

	private FishingShipData ShipData = new FishingShipData();

	public ESailTime LocalSailingTime;

	public Dictionary<int, IFishingHandBook> FishingItemHandBookDataMap = new Dictionary<int, IFishingHandBook>();

	public Dictionary<int, IFishingReward> FishingItemHandBookRewardMap = new Dictionary<int, IFishingReward>();

	public List<int> FishingItemHandBookUnlockTraceList = new List<int>();

	public List<int> RoleTalkIds;

	public List<int> UnlockPort = new List<int>();

	public int CurrentShipSkin;

	public List<int> UnlockShipSkin = new List<int>();

	private static FishingModel? _Instance;

	public int UnlockFishingTechCount
	{
		get
		{
			int num = 0;
			foreach (FishingTechInfo value in FishingTechDataMap.Values)
			{
				if (value.Level > 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int AllFishingTechCount => FishingConfig.Instance.GetFishingTechList().Count;

	public bool IsInDock => DockIdInternal > 0;

	public int DockId
	{
		get
		{
			return DockIdInternal;
		}
		set
		{
			DockIdInternal = value;
			EventSystem.Instance.Emit(EEventName.FishingRefreshDockId, DockIdInternal);
		}
	}

	public int AllFishingItemCount
	{
		get
		{
			//IL_0015: Unknown result type (might be due to invalid IL or missing references)
			//IL_001a: Unknown result type (might be due to invalid IL or missing references)
			int num = 0;
			foreach (FishingItem item in FishingConfig.Instance.GetAllFishingItemConfig())
			{
				FishingItem current = item;
				if (current.IllustratedNum > 0)
				{
					num++;
				}
			}
			return num;
		}
	}

	public int UnLockFishingItemCount => FishingItemHandBookDataMap.Count;

	public static FishingModel Instance => _Instance;

	public void SetFishingLevelUpInfo(FishingLevelUpData data)
	{
		if (LastFishingLevelUpDataInternal == null)
		{
			LastFishingLevelUpDataInternal = data;
		}
		else
		{
			LastFishingLevelUpDataInternal.CurrentLevel = data.CurrentLevel;
		}
	}

	public FishingLevelUpData? GetFishingLevelUpInfo()
	{
		return LastFishingLevelUpDataInternal;
	}

	public void ClearLastFishingExp()
	{
		LastFishingLevelUpDataInternal = null;
	}

	protected override bool OnInit()
	{
		FishingReputationItemId = ConfigCommonParamById.GetIntConfig("FishingSailingExpItemId").Value;
		IReadOnlyList<int> intArrayConfig = ConfigCommonParamById.GetIntArrayConfig("FishingShipFixCost");
		FishingShipFixItem = intArrayConfig[0];
		FishingShipFixCost = ConfigCommonParamById.GetIntConfig("FishingShipFixCostCount").Value;
		TempFishingPointLimit = ConfigCommonParamById.GetIntConfig("FishingMaxBaitCount").GetValueOrDefault();
		FishingSlotCountTech = ConfigCommonParamById.GetIntConfig("FishingSlotCountTech").GetValueOrDefault();
		FishingBagRedPercentage = ConfigCommonParamById.GetIntConfig("FishingBagRedPercentage").GetValueOrDefault();
		InitTechNodeMap();
		return true;
	}

	private void InitTechNodeMap()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (FishingTech fishingTech in FishingConfig.Instance.GetFishingTechList())
		{
			FishingTech current = fishingTech;
			if (current.Type == 4 || current.Type == 5)
			{
				if (!RoleTechNodeMap.TryGetValue(current.Type, out List<IFishingTechNode> value))
				{
					value = new List<IFishingTechNode>();
				}
				FishingTechNode item = new FishingTechNode
				{
					ConfigId = current.Id,
					NodeType = (EFishingTechNodeType)current.Type,
					Area = current.Area,
					PreNode = current.PreNode
				};
				value.Add(item);
				RoleTechNodeMap[current.Type] = value;
			}
			else
			{
				if (!NormalTechNodeMap.TryGetValue(current.Area, out List<IFishingTechNode> value2))
				{
					value2 = new List<IFishingTechNode>();
				}
				FishingTechNode item2 = new FishingTechNode
				{
					ConfigId = current.Id,
					NodeType = (EFishingTechNodeType)current.Type,
					Area = current.Area,
					PreNode = current.PreNode
				};
				value2.Add(item2);
				NormalTechNodeMap[current.Area] = value2;
			}
		}
	}

	public int GetFishingReputationLevelByItemCount(int itemCount)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FishingReputation> allFishingReputation = FishingConfig.Instance.GetAllFishingReputation();
		int num = 1;
		foreach (FishingReputation item in allFishingReputation)
		{
			FishingReputation current = item;
			if (itemCount >= current.Exp && num <= current.Level)
			{
				num = current.Level;
			}
		}
		return num;
	}

	public int GetConfigMaxFishingReputationLevel()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FishingReputation> allFishingReputation = FishingConfig.Instance.GetAllFishingReputation();
		int num = 0;
		foreach (FishingReputation item in allFishingReputation)
		{
			FishingReputation current = item;
			if (num <= current.Level)
			{
				num = current.Level;
			}
		}
		return num;
	}

	private void SetCageData(int sceneId, IEnumerable<OneFishCage> cages)
	{
		if (!CageDataMapMap.TryGetValue(sceneId, out Dictionary<int, DockyardCageData> value))
		{
			value = new Dictionary<int, DockyardCageData>();
		}
		foreach (OneFishCage cage in cages)
		{
			DockyardCageData value2 = new DockyardCageData(cage);
			value[cage.Id] = value2;
		}
		CageDataMapMap[sceneId] = value;
	}

	public void SetCageDataMapFromServer(Dictionary<int, SceneFishCageInfo> dataMap)
	{
		CageDataMapMap.Clear();
		foreach (int key in dataMap.Keys)
		{
			RepeatedField<OneFishCage> cages = dataMap[key].Cages;
			SetCageData(key, (IEnumerable<OneFishCage>)cages);
		}
	}

	public void AddCageDataFromServer(int sceneId, OneFishCage cageInfo)
	{
		if (!CageDataMapMap.TryGetValue(sceneId, out Dictionary<int, DockyardCageData> value))
		{
			value = new Dictionary<int, DockyardCageData>();
		}
		value[cageInfo.Id] = new DockyardCageData(cageInfo);
		CageDataMapMap[sceneId] = value;
	}

	public DockyardItemBlockOriginalData? GetDataByCage(int configId, int uniqueId)
	{
		return GetCageDataByConfigId(configId)?.GetData(uniqueId);
	}

	public DockyardCageData? GetCageDataByConfigId(int configId)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		InstanceDungeon value = GameModeModel.Instance.InstanceDungeon.Value;
		int id = value.Id;
		if (!CageDataMapMap.TryGetValue(id, out Dictionary<int, DockyardCageData> value2))
		{
			return null;
		}
		if (value2.TryGetValue(configId, out var value3))
		{
			return value3;
		}
		return null;
	}

	public List<DockyardItemBlockOriginalData> GetCageDataList(int entityId)
	{
		DockyardCageData cageDataByConfigId = GetCageDataByConfigId(entityId);
		if (cageDataByConfigId == null)
		{
			return new List<DockyardItemBlockOriginalData>();
		}
		return cageDataByConfigId.GetDataList();
	}

	private void CreateInteractData(HandInInfo data)
	{
		if (!InteractDataMapMap.TryGetValue(data.Id, out Dictionary<int, DockyardItemBlockOriginalData> value))
		{
			value = new Dictionary<int, DockyardItemBlockOriginalData>();
		}
		foreach (FishingItemInfo fishingItem in data.FishingItems)
		{
			DockyardItemBlockOriginalData dockyardItemBlockOriginalData = new DockyardItemBlockOriginalData(fishingItem);
			value[dockyardItemBlockOriginalData.IncId] = dockyardItemBlockOriginalData;
		}
		InteractDataMapMap[data.Id] = value;
	}

	public void SetInteractData(IEnumerable<HandInInfo> dataList)
	{
		foreach (HandInInfo data in dataList)
		{
			CreateInteractData(data);
		}
	}

	public void UpdateInteractData(HandInInfo data)
	{
		if (!InteractDataMapMap.TryGetValue(data.Id, out Dictionary<int, DockyardItemBlockOriginalData> value))
		{
			value = new Dictionary<int, DockyardItemBlockOriginalData>();
		}
		value.Clear();
		foreach (FishingItemInfo fishingItem in data.FishingItems)
		{
			DockyardItemBlockOriginalData dockyardItemBlockOriginalData = new DockyardItemBlockOriginalData(fishingItem);
			value[dockyardItemBlockOriginalData.IncId] = dockyardItemBlockOriginalData;
		}
		InteractDataMapMap[data.Id] = value;
	}

	public DockyardItemBlockOriginalData? GetDataByInteract(int configId, int uniqueId)
	{
		if (!InteractDataMapMap.TryGetValue(configId, out Dictionary<int, DockyardItemBlockOriginalData> value))
		{
			return null;
		}
		if (value.TryGetValue(uniqueId, out var value2))
		{
			return value2;
		}
		return null;
	}

	public Dictionary<int, DockyardItemBlockOriginalData>? GetDataMapByInteract(int configId)
	{
		if (InteractDataMapMap.TryGetValue(configId, out Dictionary<int, DockyardItemBlockOriginalData> value))
		{
			return value;
		}
		return null;
	}

	public void SetAllFishingPointData(Dictionary<int, SceneFishPointInfo> dataMap)
	{
		ClearAllFishingPointData();
		foreach (int key in dataMap.Keys)
		{
			RepeatedField<OneFishPointInfo> fishPoints = dataMap[key].FishPoints;
			RepeatedField<TempFishPointInfo> tempFishPoints = dataMap[key].TempFishPoints;
			if (!FishingPointSceneId2PbEntityId.TryGetValue(key, out HashSet<int> value))
			{
				value = new HashSet<int>();
				FishingPointSceneId2PbEntityId[key] = value;
			}
			foreach (OneFishPointInfo item in fishPoints)
			{
				SetOneFishingPointData(key, value, item);
			}
			foreach (TempFishPointInfo item2 in tempFishPoints)
			{
				SetTempFishingPointData(key, item2);
			}
		}
	}

	private void ClearAllFishingPointData()
	{
		FishingPointDataPbEntityIdMap.Clear();
		FishingPointSceneId2PbEntityId.Clear();
		FishingPointId2EntityId.Clear();
		TempFishingPointDataMap.Clear();
	}

	public void RefreshFishingPointData(int sceneId, OneFishPointInfo fishPoint)
	{
		if (!FishingPointSceneId2PbEntityId.TryGetValue(sceneId, out HashSet<int> value))
		{
			value = new HashSet<int>();
			FishingPointSceneId2PbEntityId[sceneId] = value;
		}
		SetOneFishingPointData(sceneId, value, fishPoint);
	}

	private void SetOneFishingPointData(int sceneId, HashSet<int> pbEntityIdSet, OneFishPointInfo fishPoint)
	{
		int entityConfigId = fishPoint.EntityConfigId;
		if (!FishingPointDataPbEntityIdMap.TryGetValue(entityConfigId, out FishingPointData value))
		{
			value = new FishingPointData();
			value.SceneId = sceneId;
			pbEntityIdSet.Add(entityConfigId);
			FishingPointDataPbEntityIdMap[entityConfigId] = value;
			FishingPointId2EntityId[fishPoint.Id] = entityConfigId;
		}
		value.Refresh(fishPoint);
		RefreshFishPointEntity(entityConfigId, value);
	}

	public void RemoveOneFishingPointData(int sceneId, OneFishPointInfo fishPoint)
	{
		int entityConfigId = fishPoint.EntityConfigId;
		if (FishingPointDataPbEntityIdMap.TryGetValue(entityConfigId, out FishingPointData value))
		{
			value.Refresh(fishPoint);
			RefreshFishPointEntity(entityConfigId, value);
		}
		if (FishingPointDataPbEntityIdMap.Remove(entityConfigId))
		{
			if (FishingPointSceneId2PbEntityId.TryGetValue(sceneId, out HashSet<int> value2))
			{
				value2.Remove(entityConfigId);
			}
			FishingPointId2EntityId.Remove(fishPoint.Id);
		}
	}

	private void RefreshFishPointEntity(int pbEntityId, FishingPointData fishData)
	{
		EntityHandle entityByPbDataId = CreatureModel.Instance.GetEntityByPbDataId(pbEntityId);
		if (entityByPbDataId != null && entityByPbDataId.Valid)
		{
			((Entity)entityByPbDataId.Entity).GetComponent<SceneItemFishingPointComponent>()?.RefreshFishingPoint(fishData);
		}
	}

	public FishingPointData? GetFishingPointDataById(int configId)
	{
		if (!FishingPointId2EntityId.TryGetValue(configId, out var value))
		{
			return null;
		}
		if (FishingPointDataPbEntityIdMap.TryGetValue(value, out FishingPointData value2))
		{
			return value2;
		}
		return null;
	}

	public int GetFishingPointEntityIdByConfigId(int configId)
	{
		if (FishingPointId2EntityId.TryGetValue(configId, out var value))
		{
			return value;
		}
		return 0;
	}

	public bool GetFishingPointHaveFinishingIdByConfigId(int configId)
	{
		if (!FishingPointId2EntityId.TryGetValue(configId, out var value))
		{
			return true;
		}
		if (!FishingPointDataPbEntityIdMap.TryGetValue(value, out FishingPointData value2))
		{
			return true;
		}
		return value2.CurrentCount <= 0;
	}

	public FishingPointData? GetFishingPointDataByPbEntityId(int pbEntityId)
	{
		if (FishingPointDataPbEntityIdMap.TryGetValue(pbEntityId, out FishingPointData value))
		{
			return value;
		}
		return null;
	}

	public List<FishingPointData> GetAllFishingPointDataBySceneId(int sceneId)
	{
		List<FishingPointData> list = new List<FishingPointData>();
		if (!FishingPointSceneId2PbEntityId.TryGetValue(sceneId, out HashSet<int> value))
		{
			return list;
		}
		foreach (int item in value)
		{
			if (FishingPointDataPbEntityIdMap.TryGetValue(item, out FishingPointData value2))
			{
				list.Add(value2);
			}
		}
		return list;
	}

	public void SetTempFishingPointData(int sceneId, TempFishPointInfo fishPoint)
	{
		long entityId = fishPoint.EntityId;
		if (!TempFishingPointDataMap.TryGetValue(entityId, out TempFishingPointData value))
		{
			value = new TempFishingPointData();
			value.SceneId = sceneId;
			TempFishingPointDataMap[entityId] = value;
		}
		value.Refresh(fishPoint);
	}

	public void RemoveTempFishingPointData(TempFishPointInfo fishPoint)
	{
		long entityId = fishPoint.EntityId;
		TempFishingPointDataMap.Remove(entityId);
	}

	public TempFishingPointData? GetTempFishingPointDataByCreatureDataId(long creatureDataId)
	{
		if (TempFishingPointDataMap.TryGetValue(creatureDataId, out TempFishingPointData value))
		{
			return value;
		}
		return null;
	}

	public int GetTempFishingPointLimit()
	{
		return TempFishingPointLimit;
	}

	public int GetTempFishingPointNum()
	{
		return TempFishingPointDataMap.Count;
	}

	public void SetFishingTechData(IEnumerable<FishingTechInfo> dataList)
	{
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		FishingTechDataMap.Clear();
		foreach (FishingTechInfo data in dataList)
		{
			int nodeId = data.NodeId;
			FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
			int[] array = fishingTechById.Effect();
			foreach (int techEffectId in array)
			{
				Nullable val = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
				if (!val.HasValue)
				{
					continue;
				}
				HashSet<int> needCheckEffectType = NeedCheckEffectType;
				FishingTechEffect value = val.Value;
				if (needCheckEffectType.Contains(value.Type))
				{
					Dictionary<int, HashSet<int>> effectType2TechIdsMap = EffectType2TechIdsMap;
					value = val.Value;
					if (!effectType2TechIdsMap.TryGetValue(value.Type, out HashSet<int> value2))
					{
						value2 = new HashSet<int>();
						Dictionary<int, HashSet<int>> effectType2TechIdsMap2 = EffectType2TechIdsMap;
						value = val.Value;
						effectType2TechIdsMap2[value.Type] = value2;
					}
					value2.Add(nodeId);
				}
			}
			FishingTechDataMap[nodeId] = data;
			EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, data.NodeId);
		}
		EventSystem.Instance.Emit(EEventName.OnFishingRoleTechRefresh, EFishingTechNodeType.MainRole);
		EventSystem.Instance.Emit(EEventName.OnFishingRoleTechRefresh, EFishingTechNodeType.Phoebe);
	}

	public void UpdateFishingTechData(FishingTechInfo data)
	{
		FishingTechDataMap[data.NodeId] = data;
		EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRefresh, data.NodeId);
	}

	public bool GetFishingTechUnlock(int techId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		FishingTechInfo valueOrDefault = FishingTechDataMap.GetValueOrDefault(techId);
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(techId);
		if (fishingTechById.UnlockCondition > 0 && (valueOrDefault == null || !valueOrDefault.Unlock))
		{
			return false;
		}
		return ((valueOrDefault != null && valueOrDefault.Level != 0) ? 1 : 0) > (false ? 1 : 0);
	}

	public bool GetFishingTechUnlockByEffectType(EFishingTechType type)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FishingTech> fishingTechList = FishingConfig.Instance.GetFishingTechList();
		IReadOnlyList<FishingTechEffect> fishingTechEffectByType = FishingConfig.Instance.GetFishingTechEffectByType((int)type);
		if (fishingTechEffectByType.Count <= 0)
		{
			return false;
		}
		FishingTechEffect val = fishingTechEffectByType[0];
		int id = val.Id;
		foreach (FishingTech item in fishingTechList)
		{
			FishingTech current = item;
			if (Array.IndexOf(current.Effect(), id) >= 0)
			{
				return GetFishingTechUnlock(current.Id);
			}
		}
		return false;
	}

	public int GetFishingCurrentLevelTechEffectByEffectType(EFishingTechType type)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FishingTech> fishingTechList = FishingConfig.Instance.GetFishingTechList();
		IReadOnlyList<FishingTechEffect> fishingTechEffectByType = FishingConfig.Instance.GetFishingTechEffectByType((int)type);
		if (fishingTechEffectByType.Count <= 0)
		{
			return 0;
		}
		FishingTechEffect val = fishingTechEffectByType[0];
		int id = val.Id;
		foreach (FishingTech item in fishingTechList)
		{
			FishingTech current = item;
			if (Array.IndexOf(current.Effect(), id) >= 0)
			{
				FishingTechDataMap.TryGetValue(current.Id, out FishingTechInfo value);
				int num = ((value != null) ? value.Level : 0);
				if (num <= 0)
				{
					return 0;
				}
				return current.Effect(num - 1);
			}
		}
		return 0;
	}

	public bool GetTechNodeCanLevelUp(int nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
		FishingTechDataMap.TryGetValue(nodeId, out FishingTechInfo value);
		if (((value != null) ? value.Level : 0) >= fishingTechById.EffectLength || !GetNodePreNodeUnlock(nodeId))
		{
			return false;
		}
		int techEffectId = fishingTechById.Effect(value.Level);
		FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
		foreach (KeyValuePair<int, int> item in fishingTechEffectById.Consume())
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public bool GetRoleTechNodeCanLevelUp(EFishingTechNodeType type)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, FishingTechInfo> item in FishingTechDataMap)
		{
			int key = item.Key;
			FishingTechInfo value = item.Value;
			FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(key);
			if (fishingTechById.Type != (int)type || value.Level >= fishingTechById.EffectLength || !GetNodePreNodeUnlock(key))
			{
				continue;
			}
			int techEffectId = fishingTechById.Effect(value.Level);
			FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
			foreach (KeyValuePair<int, int> item2 in fishingTechEffectById.Consume())
			{
				if (InventoryModel.Instance.GetItemCountByConfigId(item2.Key) >= item2.Value)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void RefreshTechCanLevelUp()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		foreach (KeyValuePair<int, FishingTechInfo> item in FishingTechDataMap)
		{
			int key = item.Key;
			FishingTechInfo value = item.Value;
			FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(key);
			if (value.Level >= fishingTechById.EffectLength || !GetNodePreNodeUnlock(key))
			{
				continue;
			}
			int techEffectId = fishingTechById.Effect(value.Level);
			FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
			foreach (KeyValuePair<int, int> item2 in fishingTechEffectById.Consume())
			{
				if (InventoryModel.Instance.GetItemCountByConfigId(item2.Key) >= item2.Value)
				{
					EventSystem.Instance.Emit(EEventName.OnFishingTechNodeRedDotRefresh, key);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnFishingRoleTechRefresh, EFishingTechNodeType.MainRole);
		EventSystem.Instance.Emit(EEventName.OnFishingRoleTechRefresh, EFishingTechNodeType.Phoebe);
	}

	public int GetTechNodeCurrentLevel(int nodeId)
	{
		FishingTechDataMap.TryGetValue(nodeId, out FishingTechInfo value);
		if (value == null)
		{
			return 0;
		}
		return value.Level;
	}

	public int GetTechNodeMaxLevel(int nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
		return fishingTechById.EffectLength;
	}

	public IFishingTechNode? GetFirstNode()
	{
		if (!NormalTechNodeMap.TryGetValue(0, out List<IFishingTechNode> value))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)5, "捕鱼活动获取首科技节点失败，请检查科技树配置", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return value[0];
	}

	public IFishingTechNode? GetLastNode()
	{
		if (!NormalTechNodeMap.TryGetValue(4, out List<IFishingTechNode> value))
		{
			Log.Instance.Error((ELogModule)202, (ELogAuthor)5, "捕鱼活动获取尾科技节点失败，请检查科技树配置", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return value[0];
	}

	public IFishingTechNode GetFirstUnlockNode()
	{
		IFishingTechNode result = null;
		foreach (List<IFishingTechNode> value2 in NormalTechNodeMap.Values)
		{
			foreach (IFishingTechNode item in value2)
			{
				if (item.NodeType != EFishingTechNodeType.Secondary)
				{
					FishingTechDataMap.TryGetValue(item.ConfigId, out FishingTechInfo value);
					if (value == null || value.Level <= 0)
					{
						return item;
					}
					result = item;
				}
			}
		}
		return result;
	}

	public IFishingTechNode? GetNormalTechNodeById(int nodeId)
	{
		foreach (List<IFishingTechNode> value in NormalTechNodeMap.Values)
		{
			foreach (IFishingTechNode item in value)
			{
				if (item.ConfigId == nodeId)
				{
					return item;
				}
			}
		}
		return null;
	}

	public IFishingTechNode? GetRoleTechNodeById(int nodeId)
	{
		foreach (List<IFishingTechNode> value in RoleTechNodeMap.Values)
		{
			foreach (IFishingTechNode item in value)
			{
				if (item.ConfigId == nodeId)
				{
					return item;
				}
			}
		}
		return null;
	}

	public bool GetNodePreNodeUnlock(int nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
		if (fishingTechById.PreNode == 0)
		{
			FishingTech fishingTechById2 = FishingConfig.Instance.GetFishingTechById(nodeId);
			if (fishingTechById2.UnlockCondition <= 0)
			{
				return true;
			}
			FishingTechDataMap.TryGetValue(nodeId, out FishingTechInfo value);
			if (value == null)
			{
				return false;
			}
			return value.Unlock;
		}
		return GetFishingTechUnlock(fishingTechById.PreNode);
	}

	public bool GetNodeLevelUpItemEnough(int nodeId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		FishingTech fishingTechById = FishingConfig.Instance.GetFishingTechById(nodeId);
		FishingTechDataMap.TryGetValue(nodeId, out FishingTechInfo value);
		int techEffectId = ((value == null || value.Level != 0) ? fishingTechById.Effect(value.Level) : fishingTechById.Effect(0));
		FishingTechEffect fishingTechEffectById = FishingConfig.Instance.GetFishingTechEffectById(techEffectId);
		foreach (KeyValuePair<int, int> item in fishingTechEffectById.Consume())
		{
			if (InventoryModel.Instance.GetItemCountByConfigId(item.Key) < item.Value)
			{
				return false;
			}
		}
		return true;
	}

	public FishingShipData GetShipData()
	{
		return ShipData;
	}

	public void SaveLocalSailingIsFix(bool isAutoFix)
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.SailingIsFix, isAutoFix);
	}

	public (int occupyGridCount, int maxGridCount) GetShipCapacityInfoTuple(int entityId)
	{
		int backpackUseSize = DockyardModel.Instance.BackpackUseSize;
		int backpackSize = DockyardModel.Instance.BackpackSize;
		return (occupyGridCount: backpackUseSize, maxGridCount: backpackSize);
	}

	public (int occupyGridCount, int maxGridCount) GetShipCageCapacityInfoTuple(int configId)
	{
		DockyardCageData cageDataByConfigId = GetCageDataByConfigId(configId);
		if (cageDataByConfigId == null)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)64, "[捕鱼系统]->获取笼子容量错误，未找到对应实体的笼子数据。", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
			return (occupyGridCount: 0, maxGridCount: 0);
		}
		OneFishCage data = cageDataByConfigId.Data;
		int count = data.Items.Count;
		int maxCount = data.MaxCount;
		return (occupyGridCount: count, maxGridCount: maxCount);
	}

	public long GetShipCageNextHarvestTimeStamp(int configId)
	{
		DockyardCageData cageDataByConfigId = GetCageDataByConfigId(configId);
		if (cageDataByConfigId == null)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)64, "[捕鱼系统]->获取笼子容量错误，未找到对应实体的笼子数据。", new ReadOnlySpan<(string, object)>(("configId", (object)configId)));
			return 0L;
		}
		return cageDataByConfigId.Data.NextUpdateTime;
	}

	public (int occupyGridCount, int maxGridCount) GetFishingPointCapacityInfoTuple(int entityId)
	{
		FishingPointData fishingPointDataByPbEntityId = GetFishingPointDataByPbEntityId(entityId);
		if (fishingPointDataByPbEntityId == null)
		{
			Log.Instance.Error((ELogModule)262, (ELogAuthor)64, "[捕鱼系统]->获取捕鱼点容量错误，未找到对应捕鱼点数据。", new ReadOnlySpan<(string, object)>(("entityId", (object)entityId)));
			return (occupyGridCount: 0, maxGridCount: 0);
		}
		int currentCount = fishingPointDataByPbEntityId.CurrentCount;
		int maxCount = fishingPointDataByPbEntityId.MaxCount;
		return (occupyGridCount: currentCount, maxGridCount: maxCount);
	}

	public string GetFishingPointAppearTimeLocalKey(int entityId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		FishingPoint value = FishingConfig.Instance.GetFishingPointConfigByEntityId(entityId).Value;
		int showItem = value.ShowItem;
		FishingItem value2 = FishingConfig.Instance.GetFishingItemConfig(showItem).Value;
		EFishingAppearTimeType time = (EFishingAppearTimeType)value2.Time;
		switch (time)
		{
		case EFishingAppearTimeType.WholeDay:
			return "Fishing_WholeDay";
		case EFishingAppearTimeType.DayOnly:
			return "Fishing_OnlyDay";
		case EFishingAppearTimeType.NightOnly:
			return "Fishing_OnlyNight";
		default:
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("entityId", entityId);
			buffer[1] = ("展示道具", showItem);
			buffer[2] = ("出没时间", time);
			instance.Error((ELogModule)262, (ELogAuthor)64, "[捕鱼系统]->获取鱼点的出没时间文本Key错误。", (ReadOnlySpan<(string, object)>)buffer);
			return string.Empty;
		}
		}
	}

	public string GetFishingPointNameLocalKey(int entityId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FishingPoint value = FishingConfig.Instance.GetFishingPointConfigByEntityId(entityId).Value;
		int showItem = value.ShowItem;
		FishingItem value2 = FishingConfig.Instance.GetFishingItemConfig(showItem).Value;
		return value2.Name;
	}

	public string GetFishingPointTechNameLocalKey(int entityId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FishingPoint value = FishingConfig.Instance.GetFishingPointConfigByEntityId(entityId).Value;
		int unlockTech = value.UnlockTech;
		FishingTag value2 = FishingConfig.Instance.GetFishingTagConfig(unlockTech).Value;
		return value2.Name;
	}

	public bool IsOnShipVehicle()
	{
		CharacterActorComponent? characterActorComponent = Global.BaseCharacter?.CharacterActorComponent;
		return ((characterActorComponent != null) ? ((EntityComponent)characterActorComponent).Entity.GetComponent<CharacterDriveVehicleComponent>() : null)?.IsOnVehicle ?? false;
	}

	public void SetHandBookData(FishingIllustratedInfo info)
	{
		foreach (OneFishingIllustratedInfo illustrated in info.IllustratedList)
		{
			if (illustrated.Id > 0)
			{
				FishingHandBook value = new FishingHandBook
				{
					Id = illustrated.Id,
					MaxSize = illustrated.MaxSize,
					MinSize = illustrated.MinSize
				};
				FishingItemHandBookDataMap[illustrated.Id] = value;
			}
		}
		foreach (FishingIllustratedRewardInfo item in info.RewardedId)
		{
			FishingReward value2 = new FishingReward
			{
				Id = item.Id,
				IsFinished = item.IsFinished,
				IsTaken = item.IsTaken,
				Current = item.Current,
				Target = item.Target
			};
			FishingItemHandBookRewardMap[item.Id] = value2;
		}
		EventSystem.Instance.Emit(EEventName.FishingRefreshHandBookRewardView);
		Instance.FishingItemHandBookUnlockTraceList = new List<int>((IEnumerable<int>)info.UnlockDetections);
	}

	public void RefreshHandBookData(OneFishingIllustratedInfo data)
	{
		if (data.Id > 0)
		{
			FishingHandBook value = new FishingHandBook
			{
				Id = data.Id,
				MaxSize = data.MaxSize,
				MinSize = data.MinSize
			};
			FishingItemHandBookDataMap[data.Id] = value;
		}
	}

	public List<int> GetFishingItemIdList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (FishingItem item in FishingConfig.Instance.GetAllFishingItemConfig())
		{
			FishingItem current = item;
			if (current.IllustratedNum > 0)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public List<IFishingHandBookItemData> GetFishingItemList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<IFishingHandBookItemData> list = new List<IFishingHandBookItemData>();
		foreach (FishingItem item2 in FishingConfig.Instance.GetAllFishingItemConfig())
		{
			FishingItem current = item2;
			if (current.IllustratedNum > 0)
			{
				FishingHandBookItemData item = new FishingHandBookItemData
				{
					Id = current.Id,
					Type = current.Category,
					Area = new List<int>(current.Area()),
					Tech = new List<int>(current.Tech()),
					Time = current.Time,
					HandBookId = current.IllustratedNum
				};
				list.Add(item);
			}
		}
		return list;
	}

	public List<EFishingSize> GetSizeIsGoldSize(int itemId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		List<EFishingSize> list = new List<EFishingSize>();
		Nullable fishingItemConfig = FishingConfig.Instance.GetFishingItemConfig(itemId);
		FishingItem value = fishingItemConfig.Value;
		if (value.SizeWeightLength < 3)
		{
			return list;
		}
		if (!FishingItemHandBookDataMap.TryGetValue(itemId, out IFishingHandBook value2))
		{
			return list;
		}
		value = fishingItemConfig.Value;
		Nullable val = value.SizeWeight(0);
		int minSize = value2.MinSize;
		IntArray value3 = val.Value;
		if (minSize <= value3.ArrayInt(1))
		{
			list.Add(EFishingSize.Silver);
		}
		value = fishingItemConfig.Value;
		Nullable val2 = value.SizeWeight(2);
		int maxSize = value2.MaxSize;
		value3 = val2.Value;
		if (maxSize >= value3.ArrayInt(0))
		{
			list.Add(EFishingSize.Golden);
		}
		return list;
	}

	public int GetHandBookRewardHaveTakenCount()
	{
		int num = 0;
		foreach (IFishingReward value in FishingItemHandBookRewardMap.Values)
		{
			if (value.IsTaken)
			{
				num++;
			}
		}
		return num;
	}

	public void RefreshHandBookDataReward(FishingIllustratedRewardInfo data)
	{
		FishingReward value = new FishingReward
		{
			Id = data.Id,
			IsFinished = data.IsFinished,
			IsTaken = data.IsTaken,
			Current = data.Current,
			Target = data.Target
		};
		FishingItemHandBookRewardMap[data.Id] = value;
		EventSystem.Instance.Emit(EEventName.FishingRefreshHandBookRewardView);
	}

	public bool GetHandBookRewardRedDotState()
	{
		foreach (IFishingReward value in FishingItemHandBookRewardMap.Values)
		{
			if (value.IsFinished && !value.IsTaken)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllHandBookRewardTaken()
	{
		foreach (IFishingReward value in FishingItemHandBookRewardMap.Values)
		{
			if (!value.IsTaken)
			{
				return false;
			}
		}
		return true;
	}

	public static FishingModel GetOrCreateInstance()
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
		_Instance = new FishingModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FishingModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
