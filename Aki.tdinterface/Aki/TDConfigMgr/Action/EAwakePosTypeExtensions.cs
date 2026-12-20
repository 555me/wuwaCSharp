using System;

namespace Aki.TDConfigMgr.Action;

public static class EAwakePosTypeExtensions
{
	public static string ToEnumString(this EAwakePosType value)
	{
		return value switch
		{
			EAwakePosType.TransformVar => "TransformVar", 
			EAwakePosType.PositionEntity => "PositionEntity", 
			_ => value.ToString(), 
		};
	}

	public static EAwakePosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAwakePosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAwakePosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAwakePosType.TransformVar;
			return false;
		}
		if (!(name == "TransformVar"))
		{
			if (name == "PositionEntity")
			{
				value = EAwakePosType.PositionEntity;
				return true;
			}
			value = EAwakePosType.TransformVar;
			return false;
		}
		value = EAwakePosType.TransformVar;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "TransformVar", "PositionEntity" };
	}

	public static EAwakePosType[] GetValues()
	{
		return new EAwakePosType[2]
		{
			EAwakePosType.TransformVar,
			EAwakePosType.PositionEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "TransformVar", "PositionEntity" };
	}
}
