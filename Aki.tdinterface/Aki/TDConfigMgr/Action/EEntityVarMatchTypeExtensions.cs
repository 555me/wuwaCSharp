using System;

namespace Aki.TDConfigMgr.Action;

public static class EEntityVarMatchTypeExtensions
{
	public static string ToEnumString(this EEntityVarMatchType value)
	{
		return value switch
		{
			EEntityVarMatchType.EntityId => "EntityId", 
			EEntityVarMatchType.EntityState => "EntityState", 
			_ => value.ToString(), 
		};
	}

	public static EEntityVarMatchType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEntityVarMatchType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEntityVarMatchType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEntityVarMatchType.EntityId;
			return false;
		}
		if (!(name == "EntityId"))
		{
			if (name == "EntityState")
			{
				value = EEntityVarMatchType.EntityState;
				return true;
			}
			value = EEntityVarMatchType.EntityId;
			return false;
		}
		value = EEntityVarMatchType.EntityId;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "EntityId", "EntityState" };
	}

	public static EEntityVarMatchType[] GetValues()
	{
		return new EEntityVarMatchType[2]
		{
			EEntityVarMatchType.EntityId,
			EEntityVarMatchType.EntityState
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "EntityId", "EntityState" };
	}
}
