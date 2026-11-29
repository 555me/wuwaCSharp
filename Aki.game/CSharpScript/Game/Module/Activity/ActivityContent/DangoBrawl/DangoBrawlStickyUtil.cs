using System.Collections.Generic;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public static class DangoBrawlStickyUtil
{
	public static DangoBrawlBackpackItemData? PickReplaceCandidate(List<DangoBrawlBackpackItemData>? abandonedFollowers, List<DangoBrawlBackpackItemData>? replacedItems, bool isLayerMode)
	{
		return Pick(abandonedFollowers, isLayerMode) ?? Pick(replacedItems, isLayerMode);
	}

	private static DangoBrawlBackpackItemData? Pick(List<DangoBrawlBackpackItemData>? candidates, bool isLayerMode)
	{
		if (candidates == null)
		{
			return null;
		}
		DangoBrawlBackpackItemData dangoBrawlBackpackItemData = null;
		foreach (DangoBrawlBackpackItemData candidate in candidates)
		{
			if ((!isLayerMode || candidate.MyTemplateType != EDangoBrawlTemplateType.Item) && (dangoBrawlBackpackItemData == null || IsBetter(candidate, dangoBrawlBackpackItemData)))
			{
				dangoBrawlBackpackItemData = candidate;
			}
		}
		return dangoBrawlBackpackItemData;
	}

	private static bool IsBetter(DangoBrawlBackpackItemData a, DangoBrawlBackpackItemData b)
	{
		if (a.MyPanelPosList.Length != b.MyPanelPosList.Length)
		{
			return a.MyPanelPosList.Length > b.MyPanelPosList.Length;
		}
		if (a.MyLeftTopPos.RowIndex != b.MyLeftTopPos.RowIndex)
		{
			return a.MyLeftTopPos.RowIndex < b.MyLeftTopPos.RowIndex;
		}
		return a.MyLeftTopPos.ColIndex < b.MyLeftTopPos.ColIndex;
	}
}
