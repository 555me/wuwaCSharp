using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightLevelData
{
	private MotorFightLevel Config;

	public MotorFightLevelData? PreMotorFightLevelData;

	private long UnlockTimeInterval;

	private int BestScoreInterval;

	private int RoleIdInterval;

	private bool IsFinishedInterval;

	public long UnlockTime
	{
		get
		{
			return UnlockTimeInterval;
		}
		set
		{
			UnlockTimeInterval = value / TimeUtil.Instance.InverseMillisecond;
		}
	}

	public bool IsUnLock
	{
		get
		{
			if (!IsPreLevelFinished())
			{
				return false;
			}
			return IsReachUnlockTime();
		}
	}

	public int BestScore
	{
		get
		{
			return BestScoreInterval;
		}
		set
		{
			BestScoreInterval = value;
		}
	}

	public bool IsFinished
	{
		get
		{
			return IsFinishedInterval;
		}
		set
		{
			IsFinishedInterval = value;
		}
	}

	public int RoleId
	{
		get
		{
			return RoleIdInterval;
		}
		set
		{
			RoleIdInterval = value;
		}
	}

	public bool HasLevelRedDot
	{
		get
		{
			if (!IsUnLock || IsFinished)
			{
				return false;
			}
			HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightLevelClicked);
			if (player == null || !player.Contains(Id))
			{
				return true;
			}
			return false;
		}
	}

	public int Id => Config.Id;

	public string LevelName => Config.LevelName;

	public string LevelDesc => Config.LevelDesc;

	public string Number => Config.SerialNumber;

	public int RewardId => Config.RewardId;

	public List<int> RecommendRoleIds => new List<int>(Config.RecommnedRoleListIter());

	public EMotorFightLevelType Type => (EMotorFightLevelType)Config.InstType;

	public string LevelTexture => Config.LevelTexture;

	public int ActivityId => Config.ActivityId;

	public int Column => Config.Column;

	public int Row => Config.Row;

	public List<int> PreLevelIds => new List<int>(Config.PreId());

	public string LevelBg => Config.LevelBg;

	public MotorFightLevelData(MotorFightLevel config)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
	}

	public bool IsReachUnlockTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (UnlockTimeInterval == 0L)
		{
			return true;
		}
		return (double)UnlockTime < serverTime;
	}

	public bool IsPreLevelFinished()
	{
		if (PreMotorFightLevelData == null)
		{
			return true;
		}
		return PreMotorFightLevelData.IsFinished;
	}

	public void ReadLevelRedDot()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.MotorFightLevelClicked);
		if (player != null)
		{
			player.Add(Id);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightLevelClicked, player);
		}
		else
		{
			HashSet<int> value = new HashSet<int> { Id };
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.MotorFightLevelClicked, value);
		}
	}
}
