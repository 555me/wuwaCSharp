using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchCommandSourceExtensions
{
	public static string ToEnumString(this EDropCatchCommandSource value)
	{
		if (value == EDropCatchCommandSource.Skill)
		{
			return "Skill";
		}
		return value.ToString();
	}

	public static EDropCatchCommandSource FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchCommandSource 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchCommandSource value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchCommandSource.Skill;
			return false;
		}
		if (name == "Skill")
		{
			value = EDropCatchCommandSource.Skill;
			return true;
		}
		value = EDropCatchCommandSource.Skill;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Skill" };
	}

	public static EDropCatchCommandSource[] GetValues()
	{
		return new EDropCatchCommandSource[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Skill" };
	}
}
