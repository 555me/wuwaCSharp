using System;

namespace Aki.TDConfigMgr.Component;

public static class EAudioControlTypeExtensions
{
	public static string ToEnumString(this EAudioControlType value)
	{
		return value switch
		{
			EAudioControlType.Gramophone => "Gramophone", 
			EAudioControlType.Traffic => "Traffic", 
			_ => value.ToString(), 
		};
	}

	public static EAudioControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAudioControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAudioControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAudioControlType.Gramophone;
			return false;
		}
		if (!(name == "Gramophone"))
		{
			if (name == "Traffic")
			{
				value = EAudioControlType.Traffic;
				return true;
			}
			value = EAudioControlType.Gramophone;
			return false;
		}
		value = EAudioControlType.Gramophone;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Gramophone", "Traffic" };
	}

	public static EAudioControlType[] GetValues()
	{
		return new EAudioControlType[2]
		{
			EAudioControlType.Gramophone,
			EAudioControlType.Traffic
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Gramophone", "Traffic" };
	}
}
