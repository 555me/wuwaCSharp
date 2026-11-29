using System;

namespace Aki.TDConfigMgr.Action;

public static class EFollowShooterLeisureInteractTypeExtensions
{
	public static string ToEnumString(this EFollowShooterLeisureInteractType value)
	{
		return value switch
		{
			EFollowShooterLeisureInteractType.ResetToPlayer => "ResetToPlayer", 
			EFollowShooterLeisureInteractType.LeaveThrowInteractionPoint => "LeaveThrowInteractionPoint", 
			_ => value.ToString(), 
		};
	}

	public static EFollowShooterLeisureInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFollowShooterLeisureInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFollowShooterLeisureInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFollowShooterLeisureInteractType.ResetToPlayer;
			return false;
		}
		if (!(name == "ResetToPlayer"))
		{
			if (name == "LeaveThrowInteractionPoint")
			{
				value = EFollowShooterLeisureInteractType.LeaveThrowInteractionPoint;
				return true;
			}
			value = EFollowShooterLeisureInteractType.ResetToPlayer;
			return false;
		}
		value = EFollowShooterLeisureInteractType.ResetToPlayer;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "ResetToPlayer", "LeaveThrowInteractionPoint" };
	}

	public static EFollowShooterLeisureInteractType[] GetValues()
	{
		return new EFollowShooterLeisureInteractType[2]
		{
			EFollowShooterLeisureInteractType.ResetToPlayer,
			EFollowShooterLeisureInteractType.LeaveThrowInteractionPoint
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "ResetToPlayer", "LeaveThrowInteractionPoint" };
	}
}
