using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESpecialProcessExtensions
{
	public static string ToEnumString(this ESpecialProcess value)
	{
		if (value == ESpecialProcess.LowMemorySceneSwitch)
		{
			return "LowMemorySceneSwitch";
		}
		return value.ToString();
	}

	public static ESpecialProcess FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialProcess 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialProcess value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialProcess.LowMemorySceneSwitch;
			return false;
		}
		if (name == "LowMemorySceneSwitch")
		{
			value = ESpecialProcess.LowMemorySceneSwitch;
			return true;
		}
		value = ESpecialProcess.LowMemorySceneSwitch;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LowMemorySceneSwitch" };
	}

	public static ESpecialProcess[] GetValues()
	{
		return new ESpecialProcess[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LowMemorySceneSwitch" };
	}
}
