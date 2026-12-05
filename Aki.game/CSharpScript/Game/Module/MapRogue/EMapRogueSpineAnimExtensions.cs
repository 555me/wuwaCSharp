using System;

namespace CSharpScript.Game.Module.MapRogue;

public static class EMapRogueSpineAnimExtensions
{
	public static string ToEnumString(this EMapRogueSpineAnim value)
	{
		return value switch
		{
			EMapRogueSpineAnim.Idle => "Idle", 
			EMapRogueSpineAnim.Move => "Run", 
			EMapRogueSpineAnim.Cheer => "Cheer", 
			EMapRogueSpineAnim.Fight => "Fight", 
			_ => value.ToString(), 
		};
	}

	public static EMapRogueSpineAnim FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMapRogueSpineAnim 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMapRogueSpineAnim value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMapRogueSpineAnim.Idle;
			return false;
		}
		switch (name)
		{
		case "Idle":
			value = EMapRogueSpineAnim.Idle;
			return true;
		case "Run":
			value = EMapRogueSpineAnim.Move;
			return true;
		case "Cheer":
			value = EMapRogueSpineAnim.Cheer;
			return true;
		case "Fight":
			value = EMapRogueSpineAnim.Fight;
			return true;
		default:
			value = EMapRogueSpineAnim.Idle;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Idle", "Run", "Cheer", "Fight" };
	}

	public static EMapRogueSpineAnim[] GetValues()
	{
		return new EMapRogueSpineAnim[4]
		{
			EMapRogueSpineAnim.Idle,
			EMapRogueSpineAnim.Move,
			EMapRogueSpineAnim.Cheer,
			EMapRogueSpineAnim.Fight
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Idle", "Move", "Cheer", "Fight" };
	}
}
