using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchGameplayLeftMsgTypeExtensions
{
	public static string ToEnumString(this EDropCatchGameplayLeftMsgType value)
	{
		return value switch
		{
			EDropCatchGameplayLeftMsgType.Gameplay => "Gameplay", 
			EDropCatchGameplayLeftMsgType.DropItem => "DropItem", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchGameplayLeftMsgType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchGameplayLeftMsgType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchGameplayLeftMsgType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchGameplayLeftMsgType.Gameplay;
			return false;
		}
		if (!(name == "Gameplay"))
		{
			if (name == "DropItem")
			{
				value = EDropCatchGameplayLeftMsgType.DropItem;
				return true;
			}
			value = EDropCatchGameplayLeftMsgType.Gameplay;
			return false;
		}
		value = EDropCatchGameplayLeftMsgType.Gameplay;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Gameplay", "DropItem" };
	}

	public static EDropCatchGameplayLeftMsgType[] GetValues()
	{
		return new EDropCatchGameplayLeftMsgType[2]
		{
			EDropCatchGameplayLeftMsgType.Gameplay,
			EDropCatchGameplayLeftMsgType.DropItem
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Gameplay", "DropItem" };
	}
}
