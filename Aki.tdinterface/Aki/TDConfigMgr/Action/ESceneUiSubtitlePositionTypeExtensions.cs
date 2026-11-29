using System;

namespace Aki.TDConfigMgr.Action;

public static class ESceneUiSubtitlePositionTypeExtensions
{
	public static string ToEnumString(this ESceneUiSubtitlePositionType value)
	{
		return value switch
		{
			ESceneUiSubtitlePositionType.Position => "Position", 
			ESceneUiSubtitlePositionType.Entity => "Entity", 
			_ => value.ToString(), 
		};
	}

	public static ESceneUiSubtitlePositionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESceneUiSubtitlePositionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESceneUiSubtitlePositionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESceneUiSubtitlePositionType.Position;
			return false;
		}
		if (!(name == "Position"))
		{
			if (name == "Entity")
			{
				value = ESceneUiSubtitlePositionType.Entity;
				return true;
			}
			value = ESceneUiSubtitlePositionType.Position;
			return false;
		}
		value = ESceneUiSubtitlePositionType.Position;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Position", "Entity" };
	}

	public static ESceneUiSubtitlePositionType[] GetValues()
	{
		return new ESceneUiSubtitlePositionType[2]
		{
			ESceneUiSubtitlePositionType.Position,
			ESceneUiSubtitlePositionType.Entity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Position", "Entity" };
	}
}
