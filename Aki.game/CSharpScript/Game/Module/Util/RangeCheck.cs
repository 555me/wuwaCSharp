using System.Collections.Generic;

namespace CSharpScript.Game.Module.Util;

public class RangeCheck
{
	public Dictionary<int, SRangeContainer>? RangeMap;

	public Vector? PlayerPosition;

	public RangeCheck()
	{
		RangeMap = new Dictionary<int, SRangeContainer>();
	}

	public bool OnInit()
	{
		return true;
	}

	public bool OnClear()
	{
		if (RangeMap != null)
		{
			foreach (SRangeContainer value in RangeMap.Values)
			{
				value.Clear();
			}
			RangeMap.Clear();
		}
		RangeMap = null;
		return true;
	}

	public SRangeContainer? GetOrAdd(int entityId)
	{
		if (RangeMap == null)
		{
			MakeRange(entityId);
			RangeMap.TryGetValue(entityId, out SRangeContainer value);
			return value;
		}
		if (!RangeMap.TryGetValue(entityId, out SRangeContainer value2))
		{
			MakeRange(entityId);
			RangeMap.TryGetValue(entityId, out value2);
		}
		return value2;
	}

	public bool MakeRange(int entityId)
	{
		if (RangeMap == null)
		{
			RangeMap = new Dictionary<int, SRangeContainer>();
		}
		SRangeContainer sRangeContainer = new SRangeContainer();
		sRangeContainer.MakeRange(entityId);
		RangeMap[entityId] = sRangeContainer;
		return true;
	}

	public int[] MapCheckReached()
	{
		List<int> list = new List<int>();
		if (RangeMap == null)
		{
			return list.ToArray();
		}
		foreach (var (num2, _) in RangeMap)
		{
			if (CheckReached(num2))
			{
				list.Add(num2);
			}
		}
		return list.ToArray();
	}

	public void MapCheckReached(List<int> result)
	{
		result.Clear();
		if (RangeMap == null)
		{
			return;
		}
		foreach (var (num2, _) in RangeMap)
		{
			if (CheckReached(num2))
			{
				result.Add(num2);
			}
		}
	}

	public bool CheckReached(int? entityId)
	{
		EntityHandle getCurrentEntity = SceneTeamModel.Instance.GetCurrentEntity;
		if (getCurrentEntity == null || !entityId.HasValue || entityId == 0)
		{
			return false;
		}
		WorldEntity? entity = getCurrentEntity.Entity;
		PlayerPosition = ((entity == null) ? null : ((Entity)entity).GetComponent<BaseActorComponent>()?.ActorLocationProxy);
		if (PlayerPosition == null || RangeMap == null)
		{
			return false;
		}
		if (!RangeMap.TryGetValue(entityId.Value, out SRangeContainer value))
		{
			return false;
		}
		return value.CheckPositionReached(PlayerPosition);
	}

	public void Remove(int entityId)
	{
		if (RangeMap != null && RangeMap.ContainsKey(entityId))
		{
			RangeMap.Remove(entityId);
		}
	}

	public int? MapCheckReachedPosition(Vector itemPosition)
	{
		int? result = null;
		if (RangeMap == null)
		{
			return result;
		}
		foreach (var (value, _) in RangeMap)
		{
			if (CheckReachedPosition(value, itemPosition))
			{
				result = value;
			}
		}
		return result;
	}

	public bool CheckReachedPosition(int? entityId, Vector itemPosition)
	{
		if (!entityId.HasValue || entityId == 0 || RangeMap == null)
		{
			return false;
		}
		if (!RangeMap.TryGetValue(entityId.Value, out SRangeContainer value))
		{
			return false;
		}
		return value.CheckPositionReached(itemPosition);
	}
}
