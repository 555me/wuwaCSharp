using System;

namespace Aki.TDConfigMgr.Action;

public static class EPhotographCameraTransformExtensions
{
	public static string ToEnumString(this EPhotographCameraTransform value)
	{
		if (value == EPhotographCameraTransform.Absolute)
		{
			return "Absolute";
		}
		return value.ToString();
	}

	public static EPhotographCameraTransform FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhotographCameraTransform 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhotographCameraTransform value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhotographCameraTransform.Absolute;
			return false;
		}
		if (name == "Absolute")
		{
			value = EPhotographCameraTransform.Absolute;
			return true;
		}
		value = EPhotographCameraTransform.Absolute;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Absolute" };
	}

	public static EPhotographCameraTransform[] GetValues()
	{
		return new EPhotographCameraTransform[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Absolute" };
	}
}
