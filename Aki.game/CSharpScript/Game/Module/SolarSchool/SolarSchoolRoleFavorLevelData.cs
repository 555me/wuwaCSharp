using System;
using System.Runtime.CompilerServices;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public sealed class SolarSchoolRoleFavorLevelData
{
	public SolarSchoolRoleData RoleData { get; }

	public SolarSchoolRoleFavorLevel Config
	{
		[CompilerGenerated]
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			return field;
		}
	}

	public SolarSchoolRoleFavorLevelData(SolarSchoolRoleData roleData, SolarSchoolRoleFavorLevel config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RoleData = roleData;
		Config = config;
	}

	public bool IsPreUnlockConditionPassed()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRoleFavorLevel config = Config;
		int preUnlockConditionId = config.PreUnlockConditionId;
		if (preUnlockConditionId != 0)
		{
			return ActivityConditionCenter.Instance.CheckGroup(preUnlockConditionId);
		}
		return true;
	}

	public bool IsUnlocked()
	{
		if (!IsFavorLevelReached())
		{
			return IsFavorValueReached();
		}
		return true;
	}

	public bool IsFavorLevelReached()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		if (RoleData.IsUnlocked)
		{
			int favorLevel = RoleData.FavorLevel;
			SolarSchoolRoleFavorLevel config = Config;
			if (favorLevel >= config.FavorLevel)
			{
				return IsPreUnlockConditionPassed();
			}
		}
		return false;
	}

	public bool IsFavorValueReached()
	{
		if (RoleData.IsUnlocked && IsCurrentLevel() && RoleData.IsFavorValueFull())
		{
			return IsPreUnlockConditionPassed();
		}
		return false;
	}

	public string GetPreUnlockConditionHintText()
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		if (IsPreUnlockConditionPassed())
		{
			return string.Empty;
		}
		SolarSchoolRoleFavorLevel config = Config;
		return SolarSchoolUtils.GetConditionHintText(config.PreUnlockConditionId);
	}

	public bool IsCurrentLevel()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		SolarSchoolRoleFavorLevel config = Config;
		return config.FavorLevel == RoleData.FavorLevel + 1;
	}

	public bool ShouldShowProgress()
	{
		if (!RoleData.IsUnlocked)
		{
			return false;
		}
		if (!IsPreUnlockConditionPassed())
		{
			return false;
		}
		if (!IsCurrentLevel())
		{
			return false;
		}
		return !IsFavorValueReached();
	}

	public int GetFavorTargetValue()
	{
		if (!IsCurrentLevel())
		{
			return 0;
		}
		return RoleData.GetCurrentLevelFavorCap();
	}

	public int GetFavorCurrentValue()
	{
		return Math.Clamp(RoleData.FavorValue, 0, GetFavorTargetValue());
	}

	public float GetFavorProgress()
	{
		int favorTargetValue = GetFavorTargetValue();
		if (favorTargetValue <= 0)
		{
			return 0f;
		}
		return (float)GetFavorCurrentValue() / (float)favorTargetValue;
	}
}
