using System;

namespace Aki.TDConfigMgr.Quest;

public static class EShowUiTypeExtensions
{
	public static string ToEnumString(this EShowUiType value)
	{
		return value switch
		{
			EShowUiType.All => "All", 
			EShowUiType.RogueAbilitySelect => "RogueAbilitySelect", 
			EShowUiType.InformationView => "InformationView", 
			EShowUiType.RogueRandomEvent => "RogueRandomEvent", 
			EShowUiType.RoleTrialActivities => "RoleTrialActivities", 
			EShowUiType.RoleSkinTrialActivities => "RoleSkinTrialActivities", 
			EShowUiType.Cook => "Cook", 
			EShowUiType.Synthetic => "Synthetic", 
			EShowUiType.Forging => "Forging", 
			EShowUiType.MowBuffDistribute => "MowBuffDistribute", 
			EShowUiType.PermanentRogueUi => "PermanentRogueUi", 
			EShowUiType.CiacconaAvgBoard => "CiacconaAvgBoard", 
			EShowUiType.ItemObtain => "ItemObtain", 
			_ => value.ToString(), 
		};
	}

	public static EShowUiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EShowUiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EShowUiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EShowUiType.All;
			return false;
		}
		switch (name)
		{
		case "All":
			value = EShowUiType.All;
			return true;
		case "RogueAbilitySelect":
			value = EShowUiType.RogueAbilitySelect;
			return true;
		case "InformationView":
			value = EShowUiType.InformationView;
			return true;
		case "RogueRandomEvent":
			value = EShowUiType.RogueRandomEvent;
			return true;
		case "RoleTrialActivities":
			value = EShowUiType.RoleTrialActivities;
			return true;
		case "RoleSkinTrialActivities":
			value = EShowUiType.RoleSkinTrialActivities;
			return true;
		case "Cook":
			value = EShowUiType.Cook;
			return true;
		case "Synthetic":
			value = EShowUiType.Synthetic;
			return true;
		case "Forging":
			value = EShowUiType.Forging;
			return true;
		case "MowBuffDistribute":
			value = EShowUiType.MowBuffDistribute;
			return true;
		case "PermanentRogueUi":
			value = EShowUiType.PermanentRogueUi;
			return true;
		case "CiacconaAvgBoard":
			value = EShowUiType.CiacconaAvgBoard;
			return true;
		case "ItemObtain":
			value = EShowUiType.ItemObtain;
			return true;
		default:
			value = EShowUiType.All;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[13]
		{
			"All", "RogueAbilitySelect", "InformationView", "RogueRandomEvent", "RoleTrialActivities", "RoleSkinTrialActivities", "Cook", "Synthetic", "Forging", "MowBuffDistribute",
			"PermanentRogueUi", "CiacconaAvgBoard", "ItemObtain"
		};
	}

	public static EShowUiType[] GetValues()
	{
		return new EShowUiType[13]
		{
			EShowUiType.All,
			EShowUiType.RogueAbilitySelect,
			EShowUiType.InformationView,
			EShowUiType.RogueRandomEvent,
			EShowUiType.RoleTrialActivities,
			EShowUiType.RoleSkinTrialActivities,
			EShowUiType.Cook,
			EShowUiType.Synthetic,
			EShowUiType.Forging,
			EShowUiType.MowBuffDistribute,
			EShowUiType.PermanentRogueUi,
			EShowUiType.CiacconaAvgBoard,
			EShowUiType.ItemObtain
		};
	}

	public static string[] GetNames()
	{
		return new string[13]
		{
			"All", "RogueAbilitySelect", "InformationView", "RogueRandomEvent", "RoleTrialActivities", "RoleSkinTrialActivities", "Cook", "Synthetic", "Forging", "MowBuffDistribute",
			"PermanentRogueUi", "CiacconaAvgBoard", "ItemObtain"
		};
	}
}
