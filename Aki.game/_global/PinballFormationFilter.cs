using System.Collections.Generic;
using Aki.Config;
using FilterDefine;

public class PinballFormationFilter : CommonFilter
{
	protected object GetPinballRoleBd(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		PinballRoleConfig value = PinballConfig.Instance.GetPinballRoleConfigById(id).Value;
		return value.Bd;
	}

	protected object GetPinballRoleClass(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		int id = (int)data;
		PinballRoleConfig value = PinballConfig.Instance.GetPinballRoleConfigById(id).Value;
		return value.GetPinballClassArray();
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.PinballRoleBd, GetPinballRoleBd);
		FilterMap.Add(FilterDefine.EFilterType.PinballRoleClass, GetPinballRoleClass);
	}
}
