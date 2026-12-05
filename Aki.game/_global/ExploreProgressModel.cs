using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.WorldMap;

[Model(0)]
public class ExploreProgressModel : ModelBase
{
	private readonly Dictionary<int, ExploreCountryData> ExploreCountryDataMap = new Dictionary<int, ExploreCountryData>();

	private readonly Dictionary<int, ExploreAreaData> ExploreAreaDataMap = new Dictionary<int, ExploreAreaData>();

	private readonly List<int> AllAreaIdList = new List<int>();

	public int SelectedCountryId;

	public int SelectedAreaId;

	private readonly Dictionary<int, int> AreaStageRewardIdToAreaIdMap = new Dictionary<int, int>();

	private readonly HashSet<int> AchievedAreaRewardIds = new HashSet<int>();

	private bool IsRedDotAreaRewardBox;

	public readonly Dictionary<int, int> OnlinePlayersAreaMap = new Dictionary<int, int>();

	public int TrackTaskAreaId;

	public string TrackTaskIconPath = "";

	private ExploreAreaItemData? TrackExploreAreaItemData;

	private HashSet<EMapNoteId> ShowNoteIdMap = new HashSet<EMapNoteId>();

	private static ExploreProgressModel? _Instance;

	public bool GetIsRedDotAreaRewardBox => IsRedDotAreaRewardBox;

	public static ExploreProgressModel Instance => _Instance;

	protected override bool OnClear()
	{
		ClearExploreAreaData();
		return true;
	}

	protected override bool OnLeaveLevel()
	{
		ClearExploreAreaData();
		return true;
	}

	public void InitializeExploreAreaData()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		List<Country> countryList = InfluenceConfig.Instance.GetCountryList();
		AreaConfig instance = AreaConfig.Instance;
		AllAreaIdList.Clear();
		foreach (Country item in countryList)
		{
			Country current = item;
			ExploreCountryData exploreCountryData = new ExploreCountryData();
			exploreCountryData.Initialize(current);
			ExploreCountryDataMap[current.Id] = exploreCountryData;
			IReadOnlyList<Area> areaConfigByCountryAndLevel = instance.GetAreaConfigByCountryAndLevel(current.Id, 2);
			if (areaConfigByCountryAndLevel != null)
			{
				foreach (Area item2 in areaConfigByCountryAndLevel)
				{
					Area current2 = item2;
					if (!current2.IsDisableInExplore)
					{
						int areaId = current2.AreaId;
						ExploreAreaData value = exploreCountryData.AddExploreAreaData(current2);
						ExploreAreaDataMap[areaId] = value;
						AllAreaIdList.Add(areaId);
					}
				}
			}
			exploreCountryData.UpdateStateAreaDataListSort();
		}
	}

	public void InitializeCurrentCountryIdAndAreaId()
	{
		AreaModel instance = AreaModel.Instance;
		SelectedCountryId = instance.GetAreaCountryId().GetValueOrDefault();
		if (SelectedCountryId <= 0)
		{
			SelectedCountryId = 1;
			Log.Instance.Info((ELogModule)221, (ELogAuthor)87, "初始化所有探索度区域数据时，找不到所在国家则选中皇龙", new ReadOnlySpan<(string, object)>(("CountryId", (object)SelectedCountryId)));
		}
		int worldMapLevelOneAreaId = MapUtil.GetWorldMapLevelOneAreaId();
		if (GetExploreAreaData(worldMapLevelOneAreaId) != null)
		{
			SelectedAreaId = worldMapLevelOneAreaId;
			return;
		}
		List<ExploreAreaData> exploreAreaDataList = GetExploreCountryData(SelectedCountryId).GetExploreAreaDataList();
		SelectedAreaId = exploreAreaDataList[0].AreaId;
		Log.Instance.Info((ELogModule)221, (ELogAuthor)87, "初始化所有探索度区域数据时，若玩家当前所在区域没有在对应区域探索数据，则选中当前国家的第一个区域", new ReadOnlySpan<(string, object)>(("AreaId", (object)SelectedAreaId)));
	}

	public void ClearExploreAreaData()
	{
		ExploreCountryDataMap.Clear();
		ExploreAreaDataMap.Clear();
		AllAreaIdList.Clear();
	}

	public void RefreshExploreAreaData(AreaExploreInfo areaExploreInfo)
	{
		if (ExploreAreaDataMap.TryGetValue(areaExploreInfo.AreaId, out ExploreAreaData value))
		{
			value.Refresh(areaExploreInfo);
		}
	}

	public ExploreCountryData? GetExploreCountryData(int countryId)
	{
		ExploreCountryDataMap.TryGetValue(countryId, out ExploreCountryData value);
		return value;
	}

	public ExploreAreaData? GetExploreAreaData(int areaId)
	{
		ExploreAreaDataMap.TryGetValue(areaId, out ExploreAreaData value);
		return value;
	}

	public IReadOnlyDictionary<int, ExploreCountryData> GetExploreCountryDataMap()
	{
		return ExploreCountryDataMap;
	}

	public IReadOnlyList<ExploreCountryData> GetExploreCountryDataList()
	{
		return new List<ExploreCountryData>(ExploreCountryDataMap.Values);
	}

	public List<ExploreAreaData> GetAllAreaDataListSortCountryState()
	{
		List<ExploreAreaData> list = new List<ExploreAreaData>();
		foreach (KeyValuePair<int, ExploreCountryData> item in ExploreCountryDataMap)
		{
			foreach (ExploreStateData stateData in item.Value.GetStateDataList())
			{
				list.AddRange(stateData.ExploreAreaDataList);
			}
		}
		return list;
	}

	public List<int> GetAllAreaIdList()
	{
		return AllAreaIdList;
	}

	public void InitAreaStageRewardIdToAreaIdMap()
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (AreaStageRewardIdToAreaIdMap.Count > 0)
		{
			return;
		}
		IReadOnlyList<ExploreProgressReward> areaStageRewardConfigList = ExploreProgressConfig.Instance.GetAreaStageRewardConfigList();
		if (areaStageRewardConfigList == null)
		{
			return;
		}
		foreach (ExploreProgressReward item in areaStageRewardConfigList)
		{
			ExploreProgressReward current = item;
			AreaStageRewardIdToAreaIdMap[current.Id] = current.Area;
		}
	}

	public void UpdateAreaStageRewardDataList(IReadOnlyList<int> rewardIds)
	{
		InitAreaStageRewardIdToAreaIdMap();
		foreach (int rewardId in rewardIds)
		{
			if (AreaStageRewardIdToAreaIdMap.TryGetValue(rewardId, out var value))
			{
				GetExploreAreaData(value)?.UpdateAchievedStageReward(rewardId);
			}
			AchievedAreaRewardIds.Add(rewardId);
		}
		CheckRedDotAreaRewardBox();
		EventSystem.Instance.Emit(EEventName.RedDotUpdateMapAreaBoxReward);
	}

	public bool IsAreaStageRewardIdAchieved(int rewardId)
	{
		return AchievedAreaRewardIds.Contains(rewardId);
	}

	public ExploreCountryData? GetCurrentCountryData()
	{
		return GetExploreCountryData(SelectedCountryId);
	}

	private void CheckRedDotAreaRewardBox()
	{
		foreach (int allAreaId in AllAreaIdList)
		{
			ExploreAreaData exploreAreaData = GetExploreAreaData(allAreaId);
			if (exploreAreaData != null && exploreAreaData.HasCanTakeStageReward())
			{
				IsRedDotAreaRewardBox = true;
				return;
			}
		}
		IsRedDotAreaRewardBox = false;
	}

	public void SureHasAreaRewardBox()
	{
		IsRedDotAreaRewardBox = true;
	}

	public bool IsCollectAllStageReward()
	{
		foreach (int allAreaId in AllAreaIdList)
		{
			ExploreAreaData exploreAreaData = GetExploreAreaData(allAreaId);
			if (exploreAreaData == null || !exploreAreaData.IsCollectAllStageReward())
			{
				return false;
			}
		}
		return true;
	}

	public void UpdatePlayPointState(int areaId, Dictionary<int, LevelPlayStateMsg> playPointStateDict)
	{
		GetExploreAreaData(areaId)?.UpdatePlayPointData(playPointStateDict);
	}

	public void UpdateTraceEntities(int areaId, int exploratoryDegree, int[] entities)
	{
		GetExploreAreaData(areaId)?.UpdateTraceEntities(exploratoryDegree, entities);
	}

	public void UpdateOnlinePlayersArea(Dictionary<int, int> areaDict)
	{
		OnlinePlayersAreaMap.Clear();
		foreach (KeyValuePair<int, int> item in areaDict)
		{
			int key = item.Key;
			int value = item.Value;
			OnlinePlayersAreaMap[key] = value;
		}
		EventSystem.Instance.Emit(EEventName.UpdateOnlinePlayersArea);
	}

	public int? GetOnlinePlayersArea(int playerId)
	{
		if (OnlinePlayersAreaMap.TryGetValue(playerId, out var value))
		{
			return value;
		}
		return null;
	}

	public List<int> GetOnlinePlayerIndexListByAreaId(int areaId)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, int> item in OnlinePlayersAreaMap)
		{
			int key = item.Key;
			int value = item.Value;
			if (AreaConfig.Instance.GetLevelOneAreaId(value) == areaId)
			{
				OnlineTeamData onlineTeamData = OnlineModel.Instance?.GetCurrentTeamListById(key);
				if (onlineTeamData != null)
				{
					_ = onlineTeamData.PlayerNumber;
					list.Add(onlineTeamData.PlayerNumber);
				}
			}
		}
		return list;
	}

	public void SetTrackTaskAreaId(int areaId, string taskIconPath)
	{
		TrackTaskAreaId = areaId;
		TrackTaskIconPath = taskIconPath;
	}

	public void ClearTrackTaskAreaId()
	{
		TrackTaskAreaId = 0;
		TrackTaskIconPath = "";
	}

	public void ClearTrackExploreAreaItemData()
	{
		TrackExploreAreaItemData = null;
	}

	public void CheckTrackExploreAreaItemData()
	{
		if (TrackExploreAreaItemData != null)
		{
			TrackExploreAreaItemData.TrackPoint();
			ClearTrackExploreAreaItemData();
		}
	}

	public void SetTrackExploreAreaItemData(int areaId, int exploreType)
	{
		ExploreAreaData exploreAreaData = GetExploreAreaData(areaId);
		if (exploreAreaData != null)
		{
			TrackExploreAreaItemData = exploreAreaData.GetExploreAreaItemData((EExploreType)exploreType);
		}
	}

	public void SetTrackExploreAreaItemData(ExploreAreaItemData data)
	{
		TrackExploreAreaItemData = data;
	}

	public void WorldMapViewClose()
	{
		ClearTrackExploreAreaItemData();
		SaveLocalAreaExplorePlayState();
	}

	private void SaveLocalAreaExplorePlayState()
	{
		int worldMapLevelOneAreaId = MapUtil.GetWorldMapLevelOneAreaId();
		ExploreAreaData? exploreAreaData = GetExploreAreaData(worldMapLevelOneAreaId);
		exploreAreaData?.SaveLocalAreaExplorePlayState();
		exploreAreaData?.ClearFlagSaveLocalAreaExplorePlayState();
	}

	public IReadOnlySet<EMapNoteId> GetLocalShowNoteIdMap()
	{
		return ShowNoteIdMap;
	}

	public void SetLocalShowNoteIdMap(EMapNoteId noteId)
	{
		ShowNoteIdMap.Add(noteId);
	}

	public void SaveToLocalShowNoteIdMap()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.ShowNoteIdMap, ShowNoteIdMap);
	}

	public void LoadLocalShowNoteIdMap()
	{
		ShowNoteIdMap = LocalStorage.GetPlayer<HashSet<EMapNoteId>>(ELocalStoragePlayerKey.ShowNoteIdMap) ?? new HashSet<EMapNoteId>();
	}

	public void ClearShowNoteIdMap()
	{
		ShowNoteIdMap.Clear();
	}

	public static ExploreProgressModel GetOrCreateInstance()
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
		_Instance = new ExploreProgressModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ExploreProgressModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
