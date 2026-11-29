using System;

namespace Aki.TDConfigMgr.Action;

public static class EPlayerAiControlTypeExtensions
{
	public static string ToEnumString(this EPlayerAiControlType value)
	{
		return value switch
		{
			EPlayerAiControlType.Enable => "Enable", 
			EPlayerAiControlType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EPlayerAiControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPlayerAiControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPlayerAiControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPlayerAiControlType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = EPlayerAiControlType.Disable;
				return true;
			}
			value = EPlayerAiControlType.Enable;
			return false;
		}
		value = EPlayerAiControlType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static EPlayerAiControlType[] GetValues()
	{
		return new EPlayerAiControlType[2]
		{
			EPlayerAiControlType.Enable,
			EPlayerAiControlType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
