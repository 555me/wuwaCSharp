using System;
using System.Collections.Generic;
using Aki.Protocol;

public class AbyssChallengeResultData
{
	private int PassTime;

	private int MinPassTime;

	private bool IfSuccess;

	private AbyssChallengeResultPlayerInfo[] PlayerInfoList = Array.Empty<AbyssChallengeResultPlayerInfo>();

	public int GetPassTime()
	{
		return PassTime;
	}

	public int GetMinPassTime()
	{
		return MinPassTime;
	}

	public bool GetIfSuccess()
	{
		return IfSuccess;
	}

	public AbyssChallengeResultPlayerInfo[] GetPlayerInfoList()
	{
		return PlayerInfoList;
	}

	public AbyssChallengeResultPlayerInfo? GetPlayerInfoByPlayerId(int playerId)
	{
		AbyssChallengeResultPlayerInfo[] playerInfoList = PlayerInfoList;
		foreach (AbyssChallengeResultPlayerInfo abyssChallengeResultPlayerInfo in playerInfoList)
		{
			if (abyssChallengeResultPlayerInfo.GetPlayerId() == playerId)
			{
				return abyssChallengeResultPlayerInfo;
			}
		}
		return null;
	}

	public void Phrase(AbyssChallengeResultInfo? data)
	{
		if (data != null)
		{
			PassTime = data.PassTime;
			MinPassTime = data.MinPassTime;
			IfSuccess = data.Success;
			PlayerInfoList = Array.Empty<AbyssChallengeResultPlayerInfo>();
			List<AbyssChallengeResultPlayerInfo> list = new List<AbyssChallengeResultPlayerInfo>();
			int count = data.PlayerInfos.Count;
			for (int i = 0; i < count; i++)
			{
				AbyssChallengeResultPlayerInfo abyssChallengeResultPlayerInfo = new AbyssChallengeResultPlayerInfo();
				abyssChallengeResultPlayerInfo.Phrase(data.PlayerInfos[i]);
				list.Add(abyssChallengeResultPlayerInfo);
			}
			PlayerInfoList = list.ToArray();
		}
	}
}
