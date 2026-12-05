using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractAdditionalInfoTypeExtensions
{
	public static string ToEnumString(this EInteractAdditionalInfoType value)
	{
		if (value == EInteractAdditionalInfoType.FishingPoint)
		{
			return "FishingPoint";
		}
		return value.ToString();
	}

	public static EInteractAdditionalInfoType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractAdditionalInfoType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractAdditionalInfoType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractAdditionalInfoType.FishingPoint;
			return false;
		}
		if (name == "FishingPoint")
		{
			value = EInteractAdditionalInfoType.FishingPoint;
			return true;
		}
		value = EInteractAdditionalInfoType.FishingPoint;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FishingPoint" };
	}

	public static EInteractAdditionalInfoType[] GetValues()
	{
		return new EInteractAdditionalInfoType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FishingPoint" };
	}
}
