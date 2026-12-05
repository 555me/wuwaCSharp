using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchModifierTypeExtensions
{
	public static string ToEnumString(this EDropCatchModifierType value)
	{
		return value switch
		{
			EDropCatchModifierType.Override => "Override", 
			EDropCatchModifierType.Rate => "Rate", 
			EDropCatchModifierType.Offset => "Offset", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchModifierType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchModifierType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchModifierType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchModifierType.Override;
			return false;
		}
		switch (name)
		{
		case "Override":
			value = EDropCatchModifierType.Override;
			return true;
		case "Rate":
			value = EDropCatchModifierType.Rate;
			return true;
		case "Offset":
			value = EDropCatchModifierType.Offset;
			return true;
		default:
			value = EDropCatchModifierType.Override;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Override", "Rate", "Offset" };
	}

	public static EDropCatchModifierType[] GetValues()
	{
		return new EDropCatchModifierType[3]
		{
			EDropCatchModifierType.Override,
			EDropCatchModifierType.Rate,
			EDropCatchModifierType.Offset
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Override", "Rate", "Offset" };
	}
}
