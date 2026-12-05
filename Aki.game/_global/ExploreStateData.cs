using System.Collections.Generic;
using Aki.Config;

public class ExploreStateData
{
	public int StateId;

	public int CountryId;

	public string StateNameKey = "TowerDefence_lock";

	public bool IsNoneState = true;

	public int SortIndex;

	public readonly List<ExploreAreaData> ExploreAreaDataList = new List<ExploreAreaData>();

	public void Initialize(int stateId, int countryId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		CountryId = countryId;
		StateId = stateId;
		if (stateId != 0)
		{
			IsNoneState = false;
			State value = ExploreProgressConfig.Instance.GetStateConfigByStateId(stateId).Value;
			StateNameKey = value.StateName;
			SortIndex = value.SortIndex;
		}
	}

	public void PushAreaData(ExploreAreaData areaData)
	{
		ExploreAreaDataList.Add(areaData);
	}

	public bool CheckPushAreaData(ExploreAreaData areaData)
	{
		if (areaData.StateId != StateId)
		{
			return false;
		}
		PushAreaData(areaData);
		return true;
	}

	public bool HasCanTakeStageReward()
	{
		foreach (ExploreAreaData exploreAreaData in ExploreAreaDataList)
		{
			if (exploreAreaData.HasCanTakeStageReward())
			{
				return true;
			}
		}
		return false;
	}
}
