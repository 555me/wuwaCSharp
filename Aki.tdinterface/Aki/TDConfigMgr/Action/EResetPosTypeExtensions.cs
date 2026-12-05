using System;

namespace Aki.TDConfigMgr.Action;

public static class EResetPosTypeExtensions
{
	public static string ToEnumString(this EResetPosType value)
	{
		return value switch
		{
			EResetPosType.PosEntity => "PosEntity", 
			EResetPosType.ResetPoint => "ResetPoint", 
			_ => value.ToString(), 
		};
	}

	public static EResetPosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EResetPosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EResetPosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EResetPosType.PosEntity;
			return false;
		}
		if (!(name == "PosEntity"))
		{
			if (name == "ResetPoint")
			{
				value = EResetPosType.ResetPoint;
				return true;
			}
			value = EResetPosType.PosEntity;
			return false;
		}
		value = EResetPosType.PosEntity;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "PosEntity", "ResetPoint" };
	}

	public static EResetPosType[] GetValues()
	{
		return new EResetPosType[2]
		{
			EResetPosType.PosEntity,
			EResetPosType.ResetPoint
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "PosEntity", "ResetPoint" };
	}
}
