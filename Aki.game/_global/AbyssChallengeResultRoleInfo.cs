using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssChallengeResultRoleInfo
{
	private int RoleSkinId;

	private int RoleLevel;

	private int DangoId;

	private AbyssChallengeRoleHonor? MainHonor;

	private AbyssChallengeRoleHonor[] SubHonor = Array.Empty<AbyssChallengeRoleHonor>();

	public int GetRoleSkinId()
	{
		return RoleSkinId;
	}

	public int GetRoleLevel()
	{
		return RoleLevel;
	}

	public int GetDangoId()
	{
		return DangoId;
	}

	public AbyssChallengeRoleHonor? GetMainHonor()
	{
		return MainHonor;
	}

	public AbyssChallengeRoleHonor[] GetSubHonor()
	{
		return SubHonor;
	}

	public void Phrase(AbyssChallengeResultRoleInfo data)
	{
		RoleSkinId = data.RoleSkinId;
		RoleLevel = data.RoleLevel;
		DangoId = data.LittleRoleId;
		MainHonor = new AbyssChallengeRoleHonor();
		MainHonor.Phrase(data.MainHonor);
		SubHonor = Array.Empty<AbyssChallengeRoleHonor>();
		List<AbyssChallengeRoleHonor> list = new List<AbyssChallengeRoleHonor>();
		int count = data.OtherHonor.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssChallengeRoleHonor abyssChallengeRoleHonor = new AbyssChallengeRoleHonor();
			abyssChallengeRoleHonor.Phrase(data.OtherHonor[i]);
			list.Add(abyssChallengeRoleHonor);
		}
		SubHonor = list.ToArray();
	}
}
