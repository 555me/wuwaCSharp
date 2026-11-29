using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.MapRogue;

public class MapGridData : IPathNode
{
	public int GridId;

	public int GridTypeId;

	public int GroundPathIndex;

	public int ExtraPathIndex = -1;

	public int GridEventId;

	public EGridEventType GridEventType;

	public int EventType = -1;

	public int WalkCost;

	public int EventCost;

	public bool IsExplore;

	public bool HasVision;

	public bool IsBlock;

	public int Lv;

	public int ToleranceLv;

	public int SkipBattleLv;

	public bool CanSkipBattle;

	public List<int> OccupiedEffectIdList = new List<int>();

	public List<int> RewardItemIdList = new List<int>();

	public CondInfo? ConditionInfo;

	public int GridIndex { get; set; }

	public int Cost { get; set; }

	public bool Walkable { get; set; }

	public void RefreshByServer(RogueResGridData data)
	{
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0113: Unknown result type (might be due to invalid IL or missing references)
		//IL_012f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0134: Unknown result type (might be due to invalid IL or missing references)
		GridId = data.ConfigId;
		WalkCost = data.Cost;
		EventCost = data.EventCost;
		IsExplore = data.IsExplore;
		HasVision = data.HasVision;
		IsBlock = data.IsBlock;
		Walkable = data.HasVision && !data.IsBlock;
		GridTypeId = data.MapType;
		GridEventId = data.EventId;
		Lv = data.RecommondLevel;
		OccupiedEffectIdList.Clear();
		OccupiedEffectIdList.AddRange((IEnumerable<int>)data.CaptureEffects);
		RewardItemIdList.Clear();
		RewardItemIdList.AddRange((IEnumerable<int>)data.PreAward);
		ConditionInfo = data.CondInfo;
		ToleranceLv = data.RecommondLevelRange;
		SkipBattleLv = data.SkipBattleLv;
		CanSkipBattle = data.CanSkipBattle;
		Nullable gridEventConfigById = MapRogueConfig.Instance.GetGridEventConfigById(GridEventId);
		int eventType;
		RogueResGridEvent val;
		if (!gridEventConfigById.HasValue)
		{
			eventType = -1;
		}
		else
		{
			val = gridEventConfigById.GetValueOrDefault();
			eventType = val.EventType;
		}
		EventType = eventType;
		int gridEventType;
		if (!gridEventConfigById.HasValue)
		{
			gridEventType = 0;
		}
		else
		{
			val = gridEventConfigById.Value;
			gridEventType = val.ShowType;
		}
		GridEventType = (EGridEventType)gridEventType;
		Cost = ((!HasEvent()) ? 1 : 1000000);
	}

	public bool HasEvent(bool? hasVision = null)
	{
		if (!(hasVision ?? HasVision))
		{
			return false;
		}
		if (!IsExplore)
		{
			return GridEventId != 0;
		}
		return false;
	}

	public bool IsValid()
	{
		return GridId != 0;
	}

	public bool NeedTriggerEvent()
	{
		if (!IsExplore)
		{
			return GridEventId != 0;
		}
		return false;
	}

	public bool IsUnlock()
	{
		if (ConditionInfo == null)
		{
			return true;
		}
		if (ConditionInfo.Id == 0)
		{
			return true;
		}
		return ConditionInfo.Current >= ConditionInfo.Target;
	}
}
