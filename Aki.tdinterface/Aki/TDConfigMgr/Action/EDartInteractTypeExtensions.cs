using System;

namespace Aki.TDConfigMgr.Action;

public static class EDartInteractTypeExtensions
{
	public static string ToEnumString(this EDartInteractType value)
	{
		return value switch
		{
			EDartInteractType.Machine => "Machine", 
			EDartInteractType.ChampionOwner => "ChampionOwner", 
			EDartInteractType.PlayableRole => "PlayableRole", 
			_ => value.ToString(), 
		};
	}

	public static EDartInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDartInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDartInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDartInteractType.Machine;
			return false;
		}
		switch (name)
		{
		case "Machine":
			value = EDartInteractType.Machine;
			return true;
		case "ChampionOwner":
			value = EDartInteractType.ChampionOwner;
			return true;
		case "PlayableRole":
			value = EDartInteractType.PlayableRole;
			return true;
		default:
			value = EDartInteractType.Machine;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Machine", "ChampionOwner", "PlayableRole" };
	}

	public static EDartInteractType[] GetValues()
	{
		return new EDartInteractType[3]
		{
			EDartInteractType.Machine,
			EDartInteractType.ChampionOwner,
			EDartInteractType.PlayableRole
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Machine", "ChampionOwner", "PlayableRole" };
	}
}
