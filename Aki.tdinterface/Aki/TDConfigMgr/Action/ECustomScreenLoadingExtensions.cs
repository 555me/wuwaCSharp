using System;

namespace Aki.TDConfigMgr.Action;

public static class ECustomScreenLoadingExtensions
{
	public static string ToEnumString(this ECustomScreenLoading value)
	{
		if (value == ECustomScreenLoading.Cyberpunk)
		{
			return "Cyberpunk";
		}
		return value.ToString();
	}

	public static ECustomScreenLoading FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECustomScreenLoading 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECustomScreenLoading value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECustomScreenLoading.Cyberpunk;
			return false;
		}
		if (name == "Cyberpunk")
		{
			value = ECustomScreenLoading.Cyberpunk;
			return true;
		}
		value = ECustomScreenLoading.Cyberpunk;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Cyberpunk" };
	}

	public static ECustomScreenLoading[] GetValues()
	{
		return new ECustomScreenLoading[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Cyberpunk" };
	}
}
