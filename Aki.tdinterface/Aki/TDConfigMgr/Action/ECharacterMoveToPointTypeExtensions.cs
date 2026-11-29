using System;

namespace Aki.TDConfigMgr.Action;

public static class ECharacterMoveToPointTypeExtensions
{
	public static string ToEnumString(this ECharacterMoveToPointType value)
	{
		return value switch
		{
			ECharacterMoveToPointType.Walk => "Walk", 
			ECharacterMoveToPointType.Adaptive => "Adaptive", 
			_ => value.ToString(), 
		};
	}

	public static ECharacterMoveToPointType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECharacterMoveToPointType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECharacterMoveToPointType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECharacterMoveToPointType.Walk;
			return false;
		}
		if (!(name == "Walk"))
		{
			if (name == "Adaptive")
			{
				value = ECharacterMoveToPointType.Adaptive;
				return true;
			}
			value = ECharacterMoveToPointType.Walk;
			return false;
		}
		value = ECharacterMoveToPointType.Walk;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Walk", "Adaptive" };
	}

	public static ECharacterMoveToPointType[] GetValues()
	{
		return new ECharacterMoveToPointType[2]
		{
			ECharacterMoveToPointType.Walk,
			ECharacterMoveToPointType.Adaptive
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Walk", "Adaptive" };
	}
}
