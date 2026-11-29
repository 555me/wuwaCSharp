using System;

namespace Aki.TDConfigMgr.Action;

public static class EMoveSceneItemTypeExtensions
{
	public static string ToEnumString(this EMoveSceneItemType value)
	{
		return value switch
		{
			EMoveSceneItemType.MoveToPoint => "MoveToPoint", 
			EMoveSceneItemType.CycleMoveToPoints => "CycleMoveToPoints", 
			EMoveSceneItemType.MoveToRelativePosition => "MoveToRelativePosition", 
			EMoveSceneItemType.MoveToEntity => "MoveToEntity", 
			_ => value.ToString(), 
		};
	}

	public static EMoveSceneItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMoveSceneItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMoveSceneItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMoveSceneItemType.MoveToPoint;
			return false;
		}
		switch (name)
		{
		case "MoveToPoint":
			value = EMoveSceneItemType.MoveToPoint;
			return true;
		case "CycleMoveToPoints":
			value = EMoveSceneItemType.CycleMoveToPoints;
			return true;
		case "MoveToRelativePosition":
			value = EMoveSceneItemType.MoveToRelativePosition;
			return true;
		case "MoveToEntity":
			value = EMoveSceneItemType.MoveToEntity;
			return true;
		default:
			value = EMoveSceneItemType.MoveToPoint;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "MoveToPoint", "CycleMoveToPoints", "MoveToRelativePosition", "MoveToEntity" };
	}

	public static EMoveSceneItemType[] GetValues()
	{
		return new EMoveSceneItemType[4]
		{
			EMoveSceneItemType.MoveToPoint,
			EMoveSceneItemType.CycleMoveToPoints,
			EMoveSceneItemType.MoveToRelativePosition,
			EMoveSceneItemType.MoveToEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "MoveToPoint", "CycleMoveToPoints", "MoveToRelativePosition", "MoveToEntity" };
	}
}
