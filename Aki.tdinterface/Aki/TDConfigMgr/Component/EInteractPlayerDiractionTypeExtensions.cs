using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractPlayerDiractionTypeExtensions
{
	public static string ToEnumString(this EInteractPlayerDiractionType value)
	{
		return value switch
		{
			EInteractPlayerDiractionType.Npc => "Npc", 
			EInteractPlayerDiractionType.LeisureInteraction => "LeisureInteraction", 
			_ => value.ToString(), 
		};
	}

	public static EInteractPlayerDiractionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractPlayerDiractionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractPlayerDiractionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractPlayerDiractionType.Npc;
			return false;
		}
		if (!(name == "Npc"))
		{
			if (name == "LeisureInteraction")
			{
				value = EInteractPlayerDiractionType.LeisureInteraction;
				return true;
			}
			value = EInteractPlayerDiractionType.Npc;
			return false;
		}
		value = EInteractPlayerDiractionType.Npc;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Npc", "LeisureInteraction" };
	}

	public static EInteractPlayerDiractionType[] GetValues()
	{
		return new EInteractPlayerDiractionType[2]
		{
			EInteractPlayerDiractionType.Npc,
			EInteractPlayerDiractionType.LeisureInteraction
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Npc", "LeisureInteraction" };
	}
}
