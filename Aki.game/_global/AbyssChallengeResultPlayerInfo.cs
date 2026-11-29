using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssChallengeResultPlayerInfo
{
	private int PlayerId;

	private int LikeCount;

	private AbyssChallengeResultRoleInfo[] RoleInfo = Array.Empty<AbyssChallengeResultRoleInfo>();

	public int GetPlayerId()
	{
		return PlayerId;
	}

	public int GetLikeCount()
	{
		return LikeCount;
	}

	public AbyssChallengeResultRoleInfo[] GetRoleInfo()
	{
		return RoleInfo;
	}

	public void SetLikeCount(int count)
	{
		LikeCount = count;
	}

	public void Phrase(AbyssChallengeResultPlayerInfo data)
	{
		PlayerId = data.PlayerId;
		LikeCount = data.LikeCount;
		RoleInfo = Array.Empty<AbyssChallengeResultRoleInfo>();
		List<AbyssChallengeResultRoleInfo> list = new List<AbyssChallengeResultRoleInfo>();
		int count = data.RoleInfos.Count;
		for (int i = 0; i < count; i++)
		{
			AbyssChallengeResultRoleInfo abyssChallengeResultRoleInfo = new AbyssChallengeResultRoleInfo();
			abyssChallengeResultRoleInfo.Phrase(data.RoleInfos[i]);
			list.Add(abyssChallengeResultRoleInfo);
		}
		RoleInfo = list.ToArray();
	}
}
