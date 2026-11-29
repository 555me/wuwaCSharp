using System;

namespace Aki.TDConfigMgr.Action;

public static class ERogueSelectRoomTypeExtensions
{
	public static string ToEnumString(this ERogueSelectRoomType value)
	{
		if (value == ERogueSelectRoomType.Role)
		{
			return "Role";
		}
		return value.ToString();
	}

	public static ERogueSelectRoomType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERogueSelectRoomType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERogueSelectRoomType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERogueSelectRoomType.Role;
			return false;
		}
		if (name == "Role")
		{
			value = ERogueSelectRoomType.Role;
			return true;
		}
		value = ERogueSelectRoomType.Role;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Role" };
	}

	public static ERogueSelectRoomType[] GetValues()
	{
		return new ERogueSelectRoomType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Role" };
	}
}
