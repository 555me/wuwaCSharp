using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;

public static class EDropCatchRoleSkillStateExtensions
{
	public static string ToEnumString(this EDropCatchRoleSkillState value)
	{
		return value switch
		{
			EDropCatchRoleSkillState.Disable => "Disable", 
			EDropCatchRoleSkillState.Enable => "Enable", 
			EDropCatchRoleSkillState.InSkill => "InSkill", 
			_ => value.ToString(), 
		};
	}

	public static EDropCatchRoleSkillState FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDropCatchRoleSkillState 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDropCatchRoleSkillState value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDropCatchRoleSkillState.Disable;
			return false;
		}
		switch (name)
		{
		case "Disable":
			value = EDropCatchRoleSkillState.Disable;
			return true;
		case "Enable":
			value = EDropCatchRoleSkillState.Enable;
			return true;
		case "InSkill":
			value = EDropCatchRoleSkillState.InSkill;
			return true;
		default:
			value = EDropCatchRoleSkillState.Disable;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Disable", "Enable", "InSkill" };
	}

	public static EDropCatchRoleSkillState[] GetValues()
	{
		return new EDropCatchRoleSkillState[3]
		{
			EDropCatchRoleSkillState.Disable,
			EDropCatchRoleSkillState.Enable,
			EDropCatchRoleSkillState.InSkill
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Disable", "Enable", "InSkill" };
	}
}
