using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.RoleLangCustomModel;
using FilterDefine;

public class RoleFilter : CommonFilter
{
	protected object GetElementConfigId(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		ElementInfo value = ((RoleDataBase)data).GetElementInfo().Value;
		return value.Id;
	}

	protected object GetWeaponType(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RoleInfo roleConfig = ((RoleDataBase)data).GetRoleConfig();
		return roleConfig.WeaponType;
	}

	protected object GetRoleTagIdList(object data, Dictionary<int, string> currentSelectMap)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataBase = (RoleDataBase)data;
		return RoleModel.Instance.GetRoleTagByRoleInfo(roleDataBase.GetRoleConfig());
	}

	protected object GetRoleLangCustom(object data, Dictionary<int, string> currentSelectMap)
	{
		RoleInstance roleInstance = (RoleInstance)data;
		return RoleLangCustomModel.Instance.GetRoleLangType(roleInstance.GetRoleId());
	}

	protected override void OnInitFilterMap()
	{
		FilterMap.Add(FilterDefine.EFilterType.Element, GetElementConfigId);
		FilterMap.Add(FilterDefine.EFilterType.Weapon, GetWeaponType);
		FilterMap.Add(FilterDefine.EFilterType.RoleTag, GetRoleTagIdList);
		FilterMap.Add(FilterDefine.EFilterType.RoleLangCustomType, GetRoleLangCustom);
	}
}
