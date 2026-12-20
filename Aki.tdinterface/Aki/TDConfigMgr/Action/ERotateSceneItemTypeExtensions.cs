using System;

namespace Aki.TDConfigMgr.Action;

public static class ERotateSceneItemTypeExtensions
{
	public static string ToEnumString(this ERotateSceneItemType value)
	{
		if (value == ERotateSceneItemType.RotateLimitedByAxis)
		{
			return "RotateLimitedByAxis";
		}
		return value.ToString();
	}

	public static ERotateSceneItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERotateSceneItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERotateSceneItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERotateSceneItemType.RotateLimitedByAxis;
			return false;
		}
		if (name == "RotateLimitedByAxis")
		{
			value = ERotateSceneItemType.RotateLimitedByAxis;
			return true;
		}
		value = ERotateSceneItemType.RotateLimitedByAxis;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RotateLimitedByAxis" };
	}

	public static ERotateSceneItemType[] GetValues()
	{
		return new ERotateSceneItemType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RotateLimitedByAxis" };
	}
}
