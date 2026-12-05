using System;

namespace Aki.TDConfigMgr.Action;

public static class EDisplayModeInSkillOpExtensions
{
	public static string ToEnumString(this EDisplayModeInSkillOp value)
	{
		return value switch
		{
			EDisplayModeInSkillOp.Ashen => "Ashen", 
			EDisplayModeInSkillOp.Hide => "Hide", 
			EDisplayModeInSkillOp.Disable => "Disable", 
			EDisplayModeInSkillOp.Show => "Show", 
			_ => value.ToString(), 
		};
	}

	public static EDisplayModeInSkillOp FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDisplayModeInSkillOp 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDisplayModeInSkillOp value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDisplayModeInSkillOp.Ashen;
			return false;
		}
		switch (name)
		{
		case "Ashen":
			value = EDisplayModeInSkillOp.Ashen;
			return true;
		case "Hide":
			value = EDisplayModeInSkillOp.Hide;
			return true;
		case "Disable":
			value = EDisplayModeInSkillOp.Disable;
			return true;
		case "Show":
			value = EDisplayModeInSkillOp.Show;
			return true;
		default:
			value = EDisplayModeInSkillOp.Ashen;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Ashen", "Hide", "Disable", "Show" };
	}

	public static EDisplayModeInSkillOp[] GetValues()
	{
		return new EDisplayModeInSkillOp[4]
		{
			EDisplayModeInSkillOp.Ashen,
			EDisplayModeInSkillOp.Hide,
			EDisplayModeInSkillOp.Disable,
			EDisplayModeInSkillOp.Show
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Ashen", "Hide", "Disable", "Show" };
	}
}
