using System;

namespace Aki.TDConfigMgr.Action;

public static class EAudioEnableTypeExtensions
{
	public static string ToEnumString(this EAudioEnableType value)
	{
		return value switch
		{
			EAudioEnableType.Enable => "Enable", 
			EAudioEnableType.Disable => "Disable", 
			_ => value.ToString(), 
		};
	}

	public static EAudioEnableType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAudioEnableType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAudioEnableType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAudioEnableType.Enable;
			return false;
		}
		if (!(name == "Enable"))
		{
			if (name == "Disable")
			{
				value = EAudioEnableType.Disable;
				return true;
			}
			value = EAudioEnableType.Enable;
			return false;
		}
		value = EAudioEnableType.Enable;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Enable", "Disable" };
	}

	public static EAudioEnableType[] GetValues()
	{
		return new EAudioEnableType[2]
		{
			EAudioEnableType.Enable,
			EAudioEnableType.Disable
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Enable", "Disable" };
	}
}
