using System.Collections.Generic;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using FilterDefine;

public class FishingItemFilter : CommonFilter
{
	protected object GetFishingItemTech(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IFishingHandBookItemData)data).Tech;
	}

	protected object GetFishingItemTime(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IFishingHandBookItemData)data).Time;
	}

	protected object GetFishingItemArea(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IFishingHandBookItemData)data).Area;
	}

	protected object GetFishingItemType(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IFishingHandBookItemData)data).Type;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.FishingTech, GetFishingItemTech);
		FilterMap.Add(FilterDefine.EFilterType.FishingTime, GetFishingItemTime);
		FilterMap.Add(FilterDefine.EFilterType.FishingArea, GetFishingItemArea);
		FilterMap.Add(FilterDefine.EFilterType.FishingType, GetFishingItemType);
	}
}
