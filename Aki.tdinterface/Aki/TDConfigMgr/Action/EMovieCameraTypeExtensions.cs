using System;

namespace Aki.TDConfigMgr.Action;

public static class EMovieCameraTypeExtensions
{
	public static string ToEnumString(this EMovieCameraType value)
	{
		return value switch
		{
			EMovieCameraType.Common => "Common", 
			EMovieCameraType.Spec => "Spec", 
			EMovieCameraType.RandomInGroup => "RandomInGroup", 
			_ => value.ToString(), 
		};
	}

	public static EMovieCameraType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMovieCameraType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMovieCameraType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMovieCameraType.Common;
			return false;
		}
		switch (name)
		{
		case "Common":
			value = EMovieCameraType.Common;
			return true;
		case "Spec":
			value = EMovieCameraType.Spec;
			return true;
		case "RandomInGroup":
			value = EMovieCameraType.RandomInGroup;
			return true;
		default:
			value = EMovieCameraType.Common;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Common", "Spec", "RandomInGroup" };
	}

	public static EMovieCameraType[] GetValues()
	{
		return new EMovieCameraType[3]
		{
			EMovieCameraType.Common,
			EMovieCameraType.Spec,
			EMovieCameraType.RandomInGroup
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Common", "Spec", "RandomInGroup" };
	}
}
