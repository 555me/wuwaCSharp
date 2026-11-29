using System.Collections.Generic;
using FilterDefine;

public class PinballRoleSelectFilter : CommonFilter
{
	protected object GetPinballRoleBd(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IPinballRoleSelectGridItemData)data).ItemData.BdId.GetValueOrDefault();
	}

	protected object GetPinballRoleClass(object data, Dictionary<int, string> currentSelectMap)
	{
		return ((IPinballRoleSelectGridItemData)data).ClassIdList;
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.PinballRoleBd, GetPinballRoleBd);
		FilterMap.Add(FilterDefine.EFilterType.PinballRoleClass, GetPinballRoleClass);
	}
}
