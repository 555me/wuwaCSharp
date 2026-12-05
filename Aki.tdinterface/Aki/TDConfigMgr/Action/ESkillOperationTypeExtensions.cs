using System;

namespace Aki.TDConfigMgr.Action;

public static class ESkillOperationTypeExtensions
{
	public static string ToEnumString(this ESkillOperationType value)
	{
		return value switch
		{
			ESkillOperationType.Enable => "Enable", 
			ESkillOperationType.Disable => "Disable", 
			ESkillOperationType.DisableSection => "DisableSection", 
			_ => value.ToString(), 
		};
	}

	public static ESkillOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESkillOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESkillOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESkillOperationType.Enable;
			return false;
		}
		switch (name)
		{
		case "Enable":
			value = ESkillOperationType.Enable;
			return true;
		case "Disable":
			value = ESkillOperationType.Disable;
			return true;
		case "DisableSection":
			value = ESkillOperationType.DisableSection;
			return true;
		default:
			value = ESkillOperationType.Enable;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Enable", "Disable", "DisableSection" };
	}

	public static ESkillOperationType[] GetValues()
	{
		return new ESkillOperationType[3]
		{
			ESkillOperationType.Enable,
			ESkillOperationType.Disable,
			ESkillOperationType.DisableSection
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Enable", "Disable", "DisableSection" };
	}
}
