using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeLevelData
{
	public readonly int Id;

	public FlagChallengeLevel LevelConfig;

	private int IndexIntl;

	private double UnlockTime;

	private EFlagChallengeLevelStatus LevelStatus;

	public int Index
	{
		get
		{
			return IndexIntl;
		}
		set
		{
			IndexIntl = value;
		}
	}

	public FlagChallengeLevelData(int id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		LevelConfig = FlagChallengeConfig.Instance.GetLevelConfig(id).Value;
	}

	public void Refresh(FlagChallengeLevelInfo levelData)
	{
		UnlockTime = MathUtils.Instance.LongToNumber(levelData.UnlockTime);
		LevelStatus = (EFlagChallengeLevelStatus)levelData.State;
	}

	public double GetUnlockTime()
	{
		return UnlockTime;
	}

	public double GetRemainTime()
	{
		return Math.Max(0.0, UnlockTime - TimeUtil.Instance.GetServerTimeStamp());
	}

	public EFlagChallengeLevelStatus GetLevelStatus()
	{
		return LevelStatus;
	}

	public bool IsReachUnlockTime()
	{
		return TimeUtil.Instance.GetServerTimeStamp() >= GetUnlockTime();
	}

	public int GetInstanceDungeonId()
	{
		return LevelConfig.InstId;
	}

	public int[] GetPreLevelIds()
	{
		return LevelConfig.PreLevelId();
	}

	public int GetUnlockLevel()
	{
		return LevelConfig.UnlockLevel;
	}

	public EFlagChallengeUiStyleType GetUiStyle()
	{
		return (EFlagChallengeUiStyleType)LevelConfig.UiStyle;
	}

	public bool IsHiddenLevel()
	{
		return LevelConfig.IsHiddenLevel;
	}

	public bool IsHidden()
	{
		if (!IsHiddenLevel())
		{
			return false;
		}
		return !FlagChallengeModel.Instance.GetFlagChallengeData(LevelConfig.ActivityId).IsAllLevelPassWithoutHidden();
	}

	public int[] GetRecommendLevel()
	{
		return LevelConfig.RecommendLevels();
	}

	public bool IsLocked()
	{
		return GetLevelStatus() == EFlagChallengeLevelStatus.Locked;
	}

	public bool IsCompleted()
	{
		return GetLevelStatus() == EFlagChallengeLevelStatus.Completed;
	}

	public bool IsUnlocked()
	{
		return GetLevelStatus() == EFlagChallengeLevelStatus.Unlocked;
	}
}
