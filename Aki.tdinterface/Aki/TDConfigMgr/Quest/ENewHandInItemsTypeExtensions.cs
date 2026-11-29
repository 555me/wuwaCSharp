using System;

namespace Aki.TDConfigMgr.Quest;

public static class ENewHandInItemsTypeExtensions
{
	public static string ToEnumString(this ENewHandInItemsType value)
	{
		if (value == ENewHandInItemsType.ProjectionMachine)
		{
			return "ProjectionMachine";
		}
		return value.ToString();
	}

	public static ENewHandInItemsType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENewHandInItemsType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENewHandInItemsType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENewHandInItemsType.ProjectionMachine;
			return false;
		}
		if (name == "ProjectionMachine")
		{
			value = ENewHandInItemsType.ProjectionMachine;
			return true;
		}
		value = ENewHandInItemsType.ProjectionMachine;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ProjectionMachine" };
	}

	public static ENewHandInItemsType[] GetValues()
	{
		return new ENewHandInItemsType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ProjectionMachine" };
	}
}
