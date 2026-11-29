using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkEffectActionTypeExtensions
{
	public static string ToEnumString(this ETalkEffectActionType value)
	{
		return value switch
		{
			ETalkEffectActionType.Play => "Play", 
			ETalkEffectActionType.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static ETalkEffectActionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkEffectActionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkEffectActionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkEffectActionType.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = ETalkEffectActionType.Stop;
				return true;
			}
			value = ETalkEffectActionType.Play;
			return false;
		}
		value = ETalkEffectActionType.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static ETalkEffectActionType[] GetValues()
	{
		return new ETalkEffectActionType[2]
		{
			ETalkEffectActionType.Play,
			ETalkEffectActionType.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
