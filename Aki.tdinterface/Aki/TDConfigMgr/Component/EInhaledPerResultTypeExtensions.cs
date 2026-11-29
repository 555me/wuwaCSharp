using System;

namespace Aki.TDConfigMgr.Component;

public static class EInhaledPerResultTypeExtensions
{
	public static string ToEnumString(this EInhaledPerResultType value)
	{
		return value switch
		{
			EInhaledPerResultType.DestroySelf => "DestroySelf", 
			EInhaledPerResultType.ChangeSelfState => "ChangeSelfState", 
			_ => value.ToString(), 
		};
	}

	public static EInhaledPerResultType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInhaledPerResultType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInhaledPerResultType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInhaledPerResultType.DestroySelf;
			return false;
		}
		if (!(name == "DestroySelf"))
		{
			if (name == "ChangeSelfState")
			{
				value = EInhaledPerResultType.ChangeSelfState;
				return true;
			}
			value = EInhaledPerResultType.DestroySelf;
			return false;
		}
		value = EInhaledPerResultType.DestroySelf;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "DestroySelf", "ChangeSelfState" };
	}

	public static EInhaledPerResultType[] GetValues()
	{
		return new EInhaledPerResultType[2]
		{
			EInhaledPerResultType.DestroySelf,
			EInhaledPerResultType.ChangeSelfState
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "DestroySelf", "ChangeSelfState" };
	}
}
