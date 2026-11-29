using System;

namespace Aki.TDConfigMgr.Component;

public static class EMonsterNpcInteractionTypeExtensions
{
	public static string ToEnumString(this EMonsterNpcInteractionType value)
	{
		return value switch
		{
			EMonsterNpcInteractionType.WallRun => "WallRun", 
			EMonsterNpcInteractionType.Hook => "Hook", 
			EMonsterNpcInteractionType.SwordRiding => "SwordRiding", 
			EMonsterNpcInteractionType.GazePerform => "GazePerform", 
			_ => value.ToString(), 
		};
	}

	public static EMonsterNpcInteractionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMonsterNpcInteractionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMonsterNpcInteractionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMonsterNpcInteractionType.WallRun;
			return false;
		}
		switch (name)
		{
		case "WallRun":
			value = EMonsterNpcInteractionType.WallRun;
			return true;
		case "Hook":
			value = EMonsterNpcInteractionType.Hook;
			return true;
		case "SwordRiding":
			value = EMonsterNpcInteractionType.SwordRiding;
			return true;
		case "GazePerform":
			value = EMonsterNpcInteractionType.GazePerform;
			return true;
		default:
			value = EMonsterNpcInteractionType.WallRun;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "WallRun", "Hook", "SwordRiding", "GazePerform" };
	}

	public static EMonsterNpcInteractionType[] GetValues()
	{
		return new EMonsterNpcInteractionType[4]
		{
			EMonsterNpcInteractionType.WallRun,
			EMonsterNpcInteractionType.Hook,
			EMonsterNpcInteractionType.SwordRiding,
			EMonsterNpcInteractionType.GazePerform
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "WallRun", "Hook", "SwordRiding", "GazePerform" };
	}
}
