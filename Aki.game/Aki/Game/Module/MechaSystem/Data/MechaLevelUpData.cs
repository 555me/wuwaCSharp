using System;
using System.Collections.Generic;
using Aki.Config;

namespace Aki.Game.Module.MechaSystem.Data;

public class MechaLevelUpData
{
	public int MinLevel { get; init; }

	public int MaxLevel { get; init; }

	public IReadOnlyDictionary<int, int> Cost { get; init; }

	public MechaLevelUpData(int modelId)
	{
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(modelId);
		if (mechaData.IsMaxLevel())
		{
			MinLevel = 0;
			MaxLevel = 0;
		}
		else
		{
			int i = mechaData.GetLevel() + 1;
			int maxLevel = mechaData.GetMaxLevel();
			MinLevel = i;
			int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(MechaSystemConfig.Instance.ExpItemId);
			int num = 0;
			for (; i <= maxLevel; i++)
			{
				Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(modelId, i);
				if (mechaLevelConfig.HasValue)
				{
					MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
					num += valueOrDefault.Exp;
					if (itemCountByConfigId >= num)
					{
						dictionary[i] = num;
						MaxLevel = i;
						continue;
					}
					if (i == MinLevel)
					{
						MinLevel = 0;
						MaxLevel = i;
						dictionary[i] = num;
					}
					break;
				}
				MinLevel = -1;
				MaxLevel = -1;
				dictionary.Clear();
				Cost = dictionary;
				return;
			}
		}
		Cost = dictionary;
	}

	public MechaLevelUpData(int modelId, bool isDebug)
	{
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		MechaBaseData mechaData = MechaSystemModel.Instance.GetMechaData(modelId);
		int i = 2;
		int maxLevel = mechaData.GetMaxLevel();
		MinLevel = i;
		int num = 0;
		for (; i <= maxLevel; i++)
		{
			Nullable mechaLevelConfig = MechaSystemConfig.Instance.GetMechaLevelConfig(modelId, i);
			if (mechaLevelConfig.HasValue)
			{
				MechaLevel valueOrDefault = mechaLevelConfig.GetValueOrDefault();
				num = (dictionary[i] = num + valueOrDefault.Exp);
				MaxLevel = i;
				continue;
			}
			MinLevel = -1;
			MaxLevel = -1;
			dictionary.Clear();
			Cost = dictionary;
			return;
		}
		Cost = dictionary;
	}
}
