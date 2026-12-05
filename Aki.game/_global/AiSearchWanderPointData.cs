using System.Collections.Generic;

internal sealed class AiSearchWanderPointData
{
	public HashSet<int> SearchedWanderPointIdSet = new HashSet<int>();

	public void AddSearchedWanderPointId(int wanderPointId)
	{
		SearchedWanderPointIdSet.Add(wanderPointId);
	}

	public void ClearSearchedWanderPointIdSet()
	{
		SearchedWanderPointIdSet.Clear();
	}

	public bool HasSearchedWanderPointId(int wanderPointId)
	{
		return SearchedWanderPointIdSet.Contains(wanderPointId);
	}
}
