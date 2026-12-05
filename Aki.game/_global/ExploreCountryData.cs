using System.Collections.Generic;
using Aki.Config;

public class ExploreCountryData
{
	private readonly Dictionary<int, ExploreAreaData> ExploreAreaDataMap = new Dictionary<int, ExploreAreaData>();

	private readonly List<ExploreAreaData> ExploreAreaDataList = new List<ExploreAreaData>();

	private readonly Dictionary<int, ExploreStateData> ExploreStateDataMap = new Dictionary<int, ExploreStateData>();

	public int CountryId { get; set; }

	public string Icon { get; set; } = "";

	public string TitleId { get; set; } = "";

	public int SortIndex { get; set; }

	public void Initialize(Country config)
	{
		CountryId = config.Id;
		TitleId = config.Title;
		Icon = config.Icon;
		SortIndex = config.SortIndex;
	}

	public ExploreAreaData AddExploreAreaData(Area areaConfig)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		int areaId = areaConfig.AreaId;
		ExploreAreaData exploreAreaData = new ExploreAreaData();
		exploreAreaData.Initialize(areaConfig);
		ExploreAreaDataMap[areaId] = exploreAreaData;
		ExploreAreaDataList.Add(exploreAreaData);
		IReadOnlyList<ExploreProgress> exploreProgressConfigListByArea = ExploreProgressConfig.Instance.GetExploreProgressConfigListByArea(areaId);
		if (exploreProgressConfigListByArea != null)
		{
			foreach (ExploreProgress item in exploreProgressConfigListByArea)
			{
				exploreAreaData.AddExploreAreaItemData(item);
			}
		}
		exploreAreaData.AddExploreAreaItemDataFinish();
		int stateId = exploreAreaData.StateId;
		ExploreStateData exploreStateData;
		if (ExploreStateDataMap.TryGetValue(stateId, out ExploreStateData value))
		{
			exploreStateData = value;
		}
		else
		{
			exploreStateData = new ExploreStateData();
			ExploreStateDataMap[stateId] = exploreStateData;
			exploreStateData.Initialize(stateId, CountryId);
		}
		exploreStateData.PushAreaData(exploreAreaData);
		return exploreAreaData;
	}

	public ExploreAreaData? GetExploreAreaData(int areaId)
	{
		return ExploreAreaDataMap.GetValueOrDefault(areaId);
	}

	public IReadOnlyDictionary<int, ExploreAreaData> GetExploreAreaDataMap()
	{
		return ExploreAreaDataMap;
	}

	public List<ExploreAreaData> GetExploreAreaDataList()
	{
		return ExploreAreaDataList;
	}

	public int GetAreaSize()
	{
		return ExploreAreaDataMap.Count;
	}

	public string GetNameId()
	{
		return TitleId;
	}

	public float GetCountryExploreProgress()
	{
		float num = 100f * (float)ExploreAreaDataList.Count;
		float num2 = 0f;
		foreach (ExploreAreaData exploreAreaData in ExploreAreaDataList)
		{
			num2 += (float)exploreAreaData.GetProgress();
		}
		return num2 / num;
	}

	public List<ExploreStateData> GetStateDataList()
	{
		List<ExploreStateData> list = new List<ExploreStateData>(ExploreStateDataMap.Values);
		if (list.Count <= 1)
		{
			return list;
		}
		list.Sort((ExploreStateData a, ExploreStateData b) => a.StateId.CompareTo(b.StateId));
		return list;
	}

	public List<ExploreAreaData>? GetAreaDataListByStateId(int stateId)
	{
		return GetStateDataByStateId(stateId)?.ExploreAreaDataList;
	}

	public ExploreStateData? GetStateDataByStateId(int stateId)
	{
		return ExploreStateDataMap.GetValueOrDefault(stateId);
	}

	public bool HasCanTakeStageReward()
	{
		return ExploreAreaDataList.Exists((ExploreAreaData data) => data.HasCanTakeStageReward());
	}

	public void UpdateStateAreaDataListSort()
	{
		foreach (ExploreStateData value in ExploreStateDataMap.Values)
		{
			value.ExploreAreaDataList.Sort((ExploreAreaData a, ExploreAreaData b) => (a.GetSortIndex() != b.GetSortIndex()) ? a.GetSortIndex().CompareTo(b.GetSortIndex()) : a.AreaId.CompareTo(b.AreaId));
		}
	}
}
