using System.Collections.Generic;
using CSharpScript.Game.Module.Manufacture.Compose;
using FilterDefine;

public class ComposeFilter : CommonFilter
{
	protected object GetComposeMenuList(object data, Dictionary<int, string> currentSelectMap)
	{
		IBaseItemData baseItemData = (IBaseItemData)data;
		if (baseItemData.MainType == EComposeListType.ReagentProduction)
		{
			return ((IReagentProductionData)data).SubType;
		}
		if (baseItemData.MainType == EComposeListType.Structure)
		{
			return ((IStructureData)data).SubType;
		}
		return 0;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.ComposeMenu, GetComposeMenuList);
	}
}
