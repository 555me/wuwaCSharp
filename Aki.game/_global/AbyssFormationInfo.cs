using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssFormationInfo
{
	private AbyssFormationRoleSelectInfo[] RoleInfoList = Array.Empty<AbyssFormationRoleSelectInfo>();

	public void Phrase(AbyssRoleSelectUpdateNotify data)
	{
		RoleInfoList = Array.Empty<AbyssFormationRoleSelectInfo>();
		List<AbyssFormationRoleSelectInfo> list = new List<AbyssFormationRoleSelectInfo>();
		int count = data.PlayerInfos.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssFormationRoleSelectInfo abyssFormationRoleSelectInfo = new AbyssFormationRoleSelectInfo();
			abyssFormationRoleSelectInfo.Phrase(data.PlayerInfos[i]);
			list.Add(abyssFormationRoleSelectInfo);
		}
		RoleInfoList = list.ToArray();
	}
}
