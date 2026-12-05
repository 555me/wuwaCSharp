using System;

namespace Aki.TDConfigMgr.Action;

public static class EStopSceneItemMoveTypeExtensions
{
	public static string ToEnumString(this EStopSceneItemMoveType value)
	{
		return value switch
		{
			EStopSceneItemMoveType.StopAtCurrentPos => "StopAtCurrentPos", 
			EStopSceneItemMoveType.StopAtNextPos => "StopAtNextPos", 
			_ => value.ToString(), 
		};
	}

	public static EStopSceneItemMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EStopSceneItemMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EStopSceneItemMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EStopSceneItemMoveType.StopAtCurrentPos;
			return false;
		}
		if (!(name == "StopAtCurrentPos"))
		{
			if (name == "StopAtNextPos")
			{
				value = EStopSceneItemMoveType.StopAtNextPos;
				return true;
			}
			value = EStopSceneItemMoveType.StopAtCurrentPos;
			return false;
		}
		value = EStopSceneItemMoveType.StopAtCurrentPos;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "StopAtCurrentPos", "StopAtNextPos" };
	}

	public static EStopSceneItemMoveType[] GetValues()
	{
		return new EStopSceneItemMoveType[2]
		{
			EStopSceneItemMoveType.StopAtCurrentPos,
			EStopSceneItemMoveType.StopAtNextPos
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "StopAtCurrentPos", "StopAtNextPos" };
	}
}
