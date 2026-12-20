using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerRoleMontageControlTypeExtensions
{
	public static string ToEnumString(this EPlayerRoleMontageControlType value)
	{
		return value switch
		{
			EPlayerRoleMontageControlType.Play => "Play", 
			EPlayerRoleMontageControlType.Stop => "Stop", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerRoleMontageControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerRoleMontageControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerRoleMontageControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerRoleMontageControlType.Play;
			return false;
		}
		if (!(name == "Play"))
		{
			if (name == "Stop")
			{
				value = EPlayerRoleMontageControlType.Stop;
				return true;
			}
			value = EPlayerRoleMontageControlType.Play;
			return false;
		}
		value = EPlayerRoleMontageControlType.Play;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Play", "Stop" };
	}

	public static EPlayerRoleMontageControlType[] GetValues()
	{
		return new EPlayerRoleMontageControlType[2]
		{
			EPlayerRoleMontageControlType.Play,
			EPlayerRoleMontageControlType.Stop
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Play", "Stop" };
	}
}
