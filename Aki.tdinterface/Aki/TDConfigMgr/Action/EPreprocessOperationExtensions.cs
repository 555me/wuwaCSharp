using System;

namespace Aki.TDConfigMgr.Action;

public static class EPreprocessOperationExtensions
{
	public static string ToEnumString(this EPreprocessOperation value)
	{
		if (value == EPreprocessOperation.FloatingSubtitleLanguageDiff)
		{
			return "FloatingSubtitleLanguageDiff";
		}
		return value.ToString();
	}

	public static EPreprocessOperation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPreprocessOperation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPreprocessOperation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPreprocessOperation.FloatingSubtitleLanguageDiff;
			return false;
		}
		if (name == "FloatingSubtitleLanguageDiff")
		{
			value = EPreprocessOperation.FloatingSubtitleLanguageDiff;
			return true;
		}
		value = EPreprocessOperation.FloatingSubtitleLanguageDiff;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FloatingSubtitleLanguageDiff" };
	}

	public static EPreprocessOperation[] GetValues()
	{
		return new EPreprocessOperation[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FloatingSubtitleLanguageDiff" };
	}
}
