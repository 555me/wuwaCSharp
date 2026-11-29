using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnableSubLevelTransitionTypeExtensions
{
	public static string ToEnumString(this EEnableSubLevelTransitionType value)
	{
		if (value == EEnableSubLevelTransitionType.SceneCapture)
		{
			return "SceneCapture";
		}
		return value.ToString();
	}

	public static EEnableSubLevelTransitionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnableSubLevelTransitionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnableSubLevelTransitionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnableSubLevelTransitionType.SceneCapture;
			return false;
		}
		if (name == "SceneCapture")
		{
			value = EEnableSubLevelTransitionType.SceneCapture;
			return true;
		}
		value = EEnableSubLevelTransitionType.SceneCapture;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SceneCapture" };
	}

	public static EEnableSubLevelTransitionType[] GetValues()
	{
		return new EEnableSubLevelTransitionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SceneCapture" };
	}
}
