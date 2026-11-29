using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssChallengePassPlayerInfo
{
	private string Name = "";

	private int PlayerId;

	private AbyssChallengePassRoleInfo[] PassRoleInfoList = Array.Empty<AbyssChallengePassRoleInfo>();

	public string GetName()
	{
		return Name;
	}

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public AbyssChallengePassRoleInfo[] GetPassRoleInfoList()
	{
		return PassRoleInfoList;
	}

	public void Phrase(AbyssChallengePassPlayerInfo data)
	{
		Name = data.Name;
		PlayerId = data.PlayerId;
		PassRoleInfoList = Array.Empty<AbyssChallengePassRoleInfo>();
		List<AbyssChallengePassRoleInfo> list = new List<AbyssChallengePassRoleInfo>();
		int count = data.RoleInfos.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssChallengePassRoleInfo abyssChallengePassRoleInfo = new AbyssChallengePassRoleInfo();
			abyssChallengePassRoleInfo.Phrase(data.RoleInfos[i]);
			list.Add(abyssChallengePassRoleInfo);
		}
		PassRoleInfoList = list.ToArray();
	}
}
