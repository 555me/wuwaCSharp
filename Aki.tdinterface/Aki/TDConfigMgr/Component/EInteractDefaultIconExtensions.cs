using System;

namespace Aki.TDConfigMgr.Component;

public static class EInteractDefaultIconExtensions
{
	public static string ToEnumString(this EInteractDefaultIcon value)
	{
		return value switch
		{
			EInteractDefaultIcon.Collect => "Collect", 
			EInteractDefaultIcon.BigTeleporter => "BigTeleporter", 
			EInteractDefaultIcon.SmallTeleporter => "SmallTeleporter", 
			EInteractDefaultIcon.TreasureBox => "TreasureBox", 
			EInteractDefaultIcon.UnknownCollect => "UnknownCollect", 
			_ => value.ToString(), 
		};
	}

	public static EInteractDefaultIcon FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInteractDefaultIcon 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInteractDefaultIcon value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInteractDefaultIcon.Collect;
			return false;
		}
		switch (name)
		{
		case "Collect":
			value = EInteractDefaultIcon.Collect;
			return true;
		case "BigTeleporter":
			value = EInteractDefaultIcon.BigTeleporter;
			return true;
		case "SmallTeleporter":
			value = EInteractDefaultIcon.SmallTeleporter;
			return true;
		case "TreasureBox":
			value = EInteractDefaultIcon.TreasureBox;
			return true;
		case "UnknownCollect":
			value = EInteractDefaultIcon.UnknownCollect;
			return true;
		default:
			value = EInteractDefaultIcon.Collect;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Collect", "BigTeleporter", "SmallTeleporter", "TreasureBox", "UnknownCollect" };
	}

	public static EInteractDefaultIcon[] GetValues()
	{
		return new EInteractDefaultIcon[5]
		{
			EInteractDefaultIcon.Collect,
			EInteractDefaultIcon.BigTeleporter,
			EInteractDefaultIcon.SmallTeleporter,
			EInteractDefaultIcon.TreasureBox,
			EInteractDefaultIcon.UnknownCollect
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Collect", "BigTeleporter", "SmallTeleporter", "TreasureBox", "UnknownCollect" };
	}
}
