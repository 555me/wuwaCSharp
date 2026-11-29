using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssFormationRoleSelectInfo
{
	private int PlayerId;

	private AbyssFormationRoleSelectDetailInfo[] RoleSelectDetailInfoList = Array.Empty<AbyssFormationRoleSelectDetailInfo>();

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public AbyssFormationRoleSelectDetailInfo[] GetRoleSelectDetailInfoList()
	{
		return RoleSelectDetailInfoList;
	}

	public void Phrase(AbyssRoleSelectInfo data)
	{
		PlayerId = data.PlayerId;
		RoleSelectDetailInfoList = Array.Empty<AbyssFormationRoleSelectDetailInfo>();
		List<AbyssFormationRoleSelectDetailInfo> list = new List<AbyssFormationRoleSelectDetailInfo>();
		int count = data.RoleInfos.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssFormationRoleSelectDetailInfo abyssFormationRoleSelectDetailInfo = new AbyssFormationRoleSelectDetailInfo();
			abyssFormationRoleSelectDetailInfo.Phrase(data.RoleInfos[i]);
			list.Add(abyssFormationRoleSelectDetailInfo);
		}
		RoleSelectDetailInfoList = list.ToArray();
	}
}
