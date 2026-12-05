using System;
using System.Collections.Generic;
using CSharpScript.Game.Common;

public class PersonalPlayerTitleData
{
	public int PlayerTitleId;

	public int? StarLevel;

	public bool IsUnLock;

	public double? UnlockTime;

	public int? CurProgress;

	public int? TargetProgress;

	public double? StartTime;

	public double? EndTime;

	public PersonalPlayerTitleData(int playerTitleId, bool isUnLock)
	{
		PlayerTitleId = playerTitleId;
		IsUnLock = isUnLock;
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.PlayerTitleRecord) ?? new Dictionary<int, bool>();
		if (IsUnLock)
		{
			if (!dictionary.ContainsKey(playerTitleId))
			{
				dictionary[playerTitleId] = true;
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.PlayerTitleRecord, dictionary);
			}
		}
		else if (dictionary.ContainsKey(playerTitleId))
		{
			dictionary.Remove(playerTitleId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.PlayerTitleRecord, dictionary);
		}
	}

	public void SetUnLockProgress(int curProgress, int targetProgress)
	{
		CurProgress = curProgress;
		TargetProgress = targetProgress;
	}

	public void UnLock(double unlockTime)
	{
		IsUnLock = true;
		UnlockTime = unlockTime;
	}

	public void SetStarLevel(int starLevel)
	{
		StarLevel = starLevel;
	}

	public void SetUnlockTime(double unlockTime)
	{
		UnlockTime = unlockTime;
	}

	public bool GetIsShowRedDot()
	{
		if (!IsUnLock)
		{
			return false;
		}
		if (IsExpired())
		{
			return false;
		}
		Dictionary<int, bool> dictionary = LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.PlayerTitleRecord) ?? new Dictionary<int, bool>();
		if (!dictionary.ContainsKey(PlayerTitleId))
		{
			return false;
		}
		return dictionary[PlayerTitleId];
	}

	public bool IsTimeLimitTitle()
	{
		if (StartTime.HasValue)
		{
			return EndTime.HasValue;
		}
		return false;
	}

	public bool IsExpired()
	{
		if (!IsTimeLimitTitle())
		{
			return false;
		}
		return TimeUtil.Instance.GetServerTime() > EndTime.Value;
	}

	public bool IsEffective()
	{
		if (IsUnLock)
		{
			return !IsExpired();
		}
		return false;
	}

	public int GetRemainingDays()
	{
		if (!IsTimeLimitTitle())
		{
			return 0;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		double num = EndTime.Value - serverTime;
		if (num <= 0.0)
		{
			return 0;
		}
		return (int)Math.Ceiling(num / (double)TimeUtil.Instance.OneDaySeconds);
	}

	public void SetTimeLimit(double startTime, double endTime)
	{
		StartTime = startTime;
		EndTime = endTime;
	}
}
