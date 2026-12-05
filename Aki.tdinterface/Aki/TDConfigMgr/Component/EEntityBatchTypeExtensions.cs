using System;

namespace Aki.TDConfigMgr.Component;

public static class EEntityBatchTypeExtensions
{
	public static string ToEnumString(this EEntityBatchType value)
	{
		if (value == EEntityBatchType.EntityList)
		{
			return "EntityList";
		}
		return value.ToString();
	}

	public static EEntityBatchType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityBatchType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityBatchType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityBatchType.EntityList;
			return false;
		}
		if (name == "EntityList")
		{
			value = EEntityBatchType.EntityList;
			return true;
		}
		value = EEntityBatchType.EntityList;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "EntityList" };
	}

	public static EEntityBatchType[] GetValues()
	{
		return new EEntityBatchType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "EntityList" };
	}
}
