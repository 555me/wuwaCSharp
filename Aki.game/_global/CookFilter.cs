using System.Collections.Generic;
using CSharpScript.Game.Module.Cook;
using FilterDefine;

public class CookFilter : CommonFilter
{
	protected object GetCookTypeList(object data, Dictionary<int, string> currentSelectMap)
	{
		if (((ICookItemData)data).MainType == ECookListType.Cooking)
		{
			return ((ICookingData)data).EffectType;
		}
		return 0;
	}

	protected object GetCookMenuList(object data, Dictionary<int, string> currentSelectMap)
	{
		if (((ICookItemData)data).MainType == ECookListType.Cooking)
		{
			return ((ICookingData)data).SubType;
		}
		return 0;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.CookMenu, GetCookMenuList);
		FilterMap.Add(FilterDefine.EFilterType.CookType, GetCookTypeList);
	}
}
