using System;
using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class DiceGameAssemblyItemFilter : CommonFilter
{
	private static object GetRarity(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		DiceGameAssemblyItemEntry diceGameAssemblyItemEntry = (DiceGameAssemblyItemEntry)data;
		int num;
		if (diceGameAssemblyItemEntry.Type != EDiceGameAssemblyItemType.Dice)
		{
			Nullable badge = DiceGameConfig.Instance.GetBadge(diceGameAssemblyItemEntry.Id);
			if (!badge.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameBadge valueOrDefault = badge.GetValueOrDefault();
				num = valueOrDefault.Rarity;
			}
		}
		else
		{
			Nullable dice = DiceGameConfig.Instance.GetDice(diceGameAssemblyItemEntry.Id);
			if (!dice.HasValue)
			{
				num = 0;
			}
			else
			{
				DiceGameDice valueOrDefault2 = dice.GetValueOrDefault();
				num = valueOrDefault2.Rarity;
			}
		}
		return num;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.DiceGameRarity, GetRarity);
	}
}
