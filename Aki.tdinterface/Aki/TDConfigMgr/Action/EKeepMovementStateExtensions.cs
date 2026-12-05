using System;

namespace Aki.TDConfigMgr.Action;

public static class EKeepMovementStateExtensions
{
	public static string ToEnumString(this EKeepMovementState value)
	{
		return value switch
		{
			EKeepMovementState.Kite => "Kite", 
			EKeepMovementState.Soar => "Soar", 
			_ => value.ToString(), 
		};
	}

	public static EKeepMovementState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EKeepMovementState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EKeepMovementState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EKeepMovementState.Kite;
			return false;
		}
		if (!(name == "Kite"))
		{
			if (name == "Soar")
			{
				value = EKeepMovementState.Soar;
				return true;
			}
			value = EKeepMovementState.Kite;
			return false;
		}
		value = EKeepMovementState.Kite;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Kite", "Soar" };
	}

	public static EKeepMovementState[] GetValues()
	{
		return new EKeepMovementState[2]
		{
			EKeepMovementState.Kite,
			EKeepMovementState.Soar
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Kite", "Soar" };
	}
}
