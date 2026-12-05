using System;

namespace Aki.TDConfigMgr.Action;

public static class EVehicleEnteringTargetExtensions
{
	public static string ToEnumString(this EVehicleEnteringTarget value)
	{
		return value switch
		{
			EVehicleEnteringTarget.Player => "Player", 
			EVehicleEnteringTarget.Npc => "Npc", 
			_ => value.ToString(), 
		};
	}

	public static EVehicleEnteringTarget FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVehicleEnteringTarget 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVehicleEnteringTarget value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVehicleEnteringTarget.Player;
			return false;
		}
		if (!(name == "Player"))
		{
			if (name == "Npc")
			{
				value = EVehicleEnteringTarget.Npc;
				return true;
			}
			value = EVehicleEnteringTarget.Player;
			return false;
		}
		value = EVehicleEnteringTarget.Player;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Player", "Npc" };
	}

	public static EVehicleEnteringTarget[] GetValues()
	{
		return new EVehicleEnteringTarget[2]
		{
			EVehicleEnteringTarget.Player,
			EVehicleEnteringTarget.Npc
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Player", "Npc" };
	}
}
