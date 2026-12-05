using System;

namespace Aki.TDConfigMgr.Action;

public static class ENewSplineMoveTargetTypeExtensions
{
	public static string ToEnumString(this ENewSplineMoveTargetType value)
	{
		return value switch
		{
			ENewSplineMoveTargetType.Player => "Player", 
			ENewSplineMoveTargetType.Npc => "Npc", 
			ENewSplineMoveTargetType.SceneItem => "SceneItem", 
			ENewSplineMoveTargetType.Vehicle => "Vehicle", 
			_ => value.ToString(), 
		};
	}

	public static ENewSplineMoveTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENewSplineMoveTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENewSplineMoveTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENewSplineMoveTargetType.Player;
			return false;
		}
		switch (name)
		{
		case "Player":
			value = ENewSplineMoveTargetType.Player;
			return true;
		case "Npc":
			value = ENewSplineMoveTargetType.Npc;
			return true;
		case "SceneItem":
			value = ENewSplineMoveTargetType.SceneItem;
			return true;
		case "Vehicle":
			value = ENewSplineMoveTargetType.Vehicle;
			return true;
		default:
			value = ENewSplineMoveTargetType.Player;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Player", "Npc", "SceneItem", "Vehicle" };
	}

	public static ENewSplineMoveTargetType[] GetValues()
	{
		return new ENewSplineMoveTargetType[4]
		{
			ENewSplineMoveTargetType.Player,
			ENewSplineMoveTargetType.Npc,
			ENewSplineMoveTargetType.SceneItem,
			ENewSplineMoveTargetType.Vehicle
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Player", "Npc", "SceneItem", "Vehicle" };
	}
}
