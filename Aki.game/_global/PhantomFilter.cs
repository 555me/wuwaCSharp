using System.Collections.Generic;
using FilterDefine;

public class PhantomFilter : CommonFilter
{
	protected object GetPhantomItemId(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IPhantomItemData)data).MonsterId;
	}

	protected object GetPhantomRarity(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IPhantomItemData)data).Rarity;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Phantom, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.PhantomRarity, GetPhantomRarity);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity1, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity2, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity3, GetPhantomItemId);
		FilterMap.Add(FilterDefine.EFilterType.VisionRarity4, GetPhantomItemId);
	}
}
