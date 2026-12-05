using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientFollowShooterLeisureInteractTypeExtensions
{
	public static string ToEnumString(this EClientFollowShooterLeisureInteractType value)
	{
		return value switch
		{
			EClientFollowShooterLeisureInteractType.PlayAnimation => "PlayAnimation", 
			EClientFollowShooterLeisureInteractType.ResetToPlayer => "ResetToPlayer", 
			EClientFollowShooterLeisureInteractType.PlaySkill => "PlaySkill", 
			_ => value.ToString(), 
		};
	}

	public static EClientFollowShooterLeisureInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientFollowShooterLeisureInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientFollowShooterLeisureInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientFollowShooterLeisureInteractType.PlayAnimation;
			return false;
		}
		switch (name)
		{
		case "PlayAnimation":
			value = EClientFollowShooterLeisureInteractType.PlayAnimation;
			return true;
		case "ResetToPlayer":
			value = EClientFollowShooterLeisureInteractType.ResetToPlayer;
			return true;
		case "PlaySkill":
			value = EClientFollowShooterLeisureInteractType.PlaySkill;
			return true;
		default:
			value = EClientFollowShooterLeisureInteractType.PlayAnimation;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "PlayAnimation", "ResetToPlayer", "PlaySkill" };
	}

	public static EClientFollowShooterLeisureInteractType[] GetValues()
	{
		return new EClientFollowShooterLeisureInteractType[3]
		{
			EClientFollowShooterLeisureInteractType.PlayAnimation,
			EClientFollowShooterLeisureInteractType.ResetToPlayer,
			EClientFollowShooterLeisureInteractType.PlaySkill
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "PlayAnimation", "ResetToPlayer", "PlaySkill" };
	}
}
