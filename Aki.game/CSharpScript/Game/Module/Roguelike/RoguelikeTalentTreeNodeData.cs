using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Roguelike;

public class RoguelikeTalentTreeNodeData
{
	public int Id;

	private Nullable ConfigInternal;

	private Nullable DescConfigInternal;

	public Action<bool, bool>? SetNodeToggleState;

	public RogueTalentTree Config
	{
		get
		{
			//IL_0029: Unknown result type (might be due to invalid IL or missing references)
			if (!ConfigInternal.HasValue)
			{
				ConfigInternal = RoguelikeConfig.Instance.GetRogueTalentTreeById(Id);
			}
			return ConfigInternal.Value;
		}
	}

	public RogueTalentTreeDesc DescConfig
	{
		get
		{
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			if (!DescConfigInternal.HasValue)
			{
				RoguelikeConfig instance = RoguelikeConfig.Instance;
				RogueTalentTree config = Config;
				DescConfigInternal = instance.GetRogueTalentTreeDescConfig(config.Describe);
			}
			return DescConfigInternal.Value;
		}
	}

	public int Index => Col - 1;

	public int Row
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RogueTalentTree config = Config;
			return config.Row;
		}
	}

	public int Col
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RogueTalentTree config = Config;
			return config.Column;
		}
	}

	public int CurLevel => RoguelikeModel.Instance.RoguelikeSkillDataMap[Id];

	public ETalentTreeNodeState State => CurLevel switch
	{
		-1 => ETalentTreeNodeState.Lock, 
		0 => ETalentTreeNodeState.Unlock, 
		_ => ETalentTreeNodeState.Active, 
	};

	public RoguelikeTalentTreeNodeData(int id)
	{
		Id = id;
	}

	public List<ICostData> GetCostData()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (State == ETalentTreeNodeState.Active)
		{
			return new List<ICostData>();
		}
		RogueParam value = RoguelikeModel.Instance.GetParamConfigBySeasonId().Value;
		int skillPoint = value.SkillPoint;
		CostData costData = new CostData
		{
			ItemId = skillPoint,
			Count = (InventoryModel.Instance?.GetItemCountByConfigId(skillPoint) ?? 0)
		};
		int cost;
		if (CurLevel >= 0)
		{
			int curLevel = CurLevel;
			RogueTalentTree config = Config;
			if (curLevel < config.ConsuleLength)
			{
				config = Config;
				cost = config.Consule(CurLevel);
				goto IL_0092;
			}
		}
		cost = 0;
		goto IL_0092;
		IL_0092:
		costData.Cost = cost;
		CostData item = costData;
		return new List<ICostData> { item };
	}

	public bool CanAfford()
	{
		List<ICostData> costData = GetCostData();
		if (costData.Count == 0)
		{
			return true;
		}
		return costData[0].Count >= costData[0].Cost;
	}
}
