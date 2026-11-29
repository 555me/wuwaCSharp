using System;

namespace Aki.TDConfigMgr.Quest;

public static class EFastReturnPosTypeExtensions
{
	public static string ToEnumString(this EFastReturnPosType value)
	{
		return value switch
		{
			EFastReturnPosType.EntityPos => "EntityPos", 
			EFastReturnPosType.GravityEntityPos => "GravityEntityPos", 
			_ => value.ToString(), 
		};
	}

	public static EFastReturnPosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFastReturnPosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFastReturnPosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFastReturnPosType.EntityPos;
			return false;
		}
		if (!(name == "EntityPos"))
		{
			if (name == "GravityEntityPos")
			{
				value = EFastReturnPosType.GravityEntityPos;
				return true;
			}
			value = EFastReturnPosType.EntityPos;
			return false;
		}
		value = EFastReturnPosType.EntityPos;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "EntityPos", "GravityEntityPos" };
	}

	public static EFastReturnPosType[] GetValues()
	{
		return new EFastReturnPosType[2]
		{
			EFastReturnPosType.EntityPos,
			EFastReturnPosType.GravityEntityPos
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "EntityPos", "GravityEntityPos" };
	}
}
