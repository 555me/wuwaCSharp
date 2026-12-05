using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.RogueBattle;

public class RogueBattleUtils
{
	public static List<IRogueBattleElementInfo> GetTokenSortElementInfo(RogueResGainData data)
	{
		List<IRogueBattleElementInfo> list = new List<IRogueBattleElementInfo>();
		foreach (ElementUnit elementUnit in data.RogueResToken.ElementUnits)
		{
			list.Add(new RogueBattleElementInfo
			{
				ElementId = elementUnit.ElementId,
				Count = elementUnit.Count,
				IsPreview = false
			});
		}
		return list;
	}

	public static int[] GetTokenSortElementInfoByCount(RogueResGainData data)
	{
		List<IRogueBattleElementInfo> list = new List<IRogueBattleElementInfo>();
		IReadOnlyList<ElementUnit> readOnlyList = new ElementUnit[0];
		if (data.RogueResToken != null)
		{
			readOnlyList = (IReadOnlyList<ElementUnit>)data.RogueResToken.ElementUnits;
		}
		else if (data.RogueResShopToken != null)
		{
			readOnlyList = (IReadOnlyList<ElementUnit>)data.RogueResShopToken.ElementUnits;
		}
		foreach (ElementUnit item in readOnlyList)
		{
			list.Add(new RogueBattleElementInfo
			{
				ElementId = item.ElementId,
				Count = item.Count,
				IsPreview = false
			});
		}
		if (list.Count <= 0)
		{
			return Array.Empty<int>();
		}
		int[] array = new int[list[0].Count];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = list[0].ElementId;
		}
		return array;
	}

	public static List<IRogueBattleElementInfo> ConvertElementUnitsToElementInfo(IReadOnlyList<ElementUnit> elementUnits)
	{
		List<IRogueBattleElementInfo> list = new List<IRogueBattleElementInfo>();
		foreach (ElementUnit elementUnit in elementUnits)
		{
			list.Add(new RogueBattleElementInfo
			{
				ElementId = elementUnit.ElementId,
				Count = elementUnit.Count,
				IsPreview = false
			});
		}
		return list;
	}
}
