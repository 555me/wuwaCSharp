using System;

namespace Aki.TDConfigMgr.Component;

public static class EInhalationPerformanceTypeExtensions
{
	public static string ToEnumString(this EInhalationPerformanceType value)
	{
		return value switch
		{
			EInhalationPerformanceType.Role => "Role", 
			EInhalationPerformanceType.SceneItem => "SceneItem", 
			_ => value.ToString(), 
		};
	}

	public static EInhalationPerformanceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInhalationPerformanceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInhalationPerformanceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInhalationPerformanceType.Role;
			return false;
		}
		if (!(name == "Role"))
		{
			if (name == "SceneItem")
			{
				value = EInhalationPerformanceType.SceneItem;
				return true;
			}
			value = EInhalationPerformanceType.Role;
			return false;
		}
		value = EInhalationPerformanceType.Role;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Role", "SceneItem" };
	}

	public static EInhalationPerformanceType[] GetValues()
	{
		return new EInhalationPerformanceType[2]
		{
			EInhalationPerformanceType.Role,
			EInhalationPerformanceType.SceneItem
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Role", "SceneItem" };
	}
}
