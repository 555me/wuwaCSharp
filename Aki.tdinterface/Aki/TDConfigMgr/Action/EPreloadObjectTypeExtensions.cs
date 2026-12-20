using System;

namespace Aki.TDConfigMgr.Action;

public static class EPreloadObjectTypeExtensions
{
	public static string ToEnumString(this EPreloadObjectType value)
	{
		return value switch
		{
			EPreloadObjectType.PreloadTrialCharacterForSkill => "PreloadTrialCharacterForSkill", 
			EPreloadObjectType.PreloadPhantomCharacterForSkill => "PreloadPhantomCharacterForSkill", 
			EPreloadObjectType.PreloadFlows => "PreloadFlows", 
			EPreloadObjectType.PreloadMp4s => "PreloadMp4s", 
			EPreloadObjectType.PreloadLinkResource => "PreloadLinkResource", 
			EPreloadObjectType.PreloadFightDataTable => "PreloadFightDataTable", 
			_ => value.ToString(), 
		};
	}

	public static EPreloadObjectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPreloadObjectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPreloadObjectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPreloadObjectType.PreloadTrialCharacterForSkill;
			return false;
		}
		switch (name)
		{
		case "PreloadTrialCharacterForSkill":
			value = EPreloadObjectType.PreloadTrialCharacterForSkill;
			return true;
		case "PreloadPhantomCharacterForSkill":
			value = EPreloadObjectType.PreloadPhantomCharacterForSkill;
			return true;
		case "PreloadFlows":
			value = EPreloadObjectType.PreloadFlows;
			return true;
		case "PreloadMp4s":
			value = EPreloadObjectType.PreloadMp4s;
			return true;
		case "PreloadLinkResource":
			value = EPreloadObjectType.PreloadLinkResource;
			return true;
		case "PreloadFightDataTable":
			value = EPreloadObjectType.PreloadFightDataTable;
			return true;
		default:
			value = EPreloadObjectType.PreloadTrialCharacterForSkill;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "PreloadTrialCharacterForSkill", "PreloadPhantomCharacterForSkill", "PreloadFlows", "PreloadMp4s", "PreloadLinkResource", "PreloadFightDataTable" };
	}

	public static EPreloadObjectType[] GetValues()
	{
		return new EPreloadObjectType[6]
		{
			EPreloadObjectType.PreloadTrialCharacterForSkill,
			EPreloadObjectType.PreloadPhantomCharacterForSkill,
			EPreloadObjectType.PreloadFlows,
			EPreloadObjectType.PreloadMp4s,
			EPreloadObjectType.PreloadLinkResource,
			EPreloadObjectType.PreloadFightDataTable
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "PreloadTrialCharacterForSkill", "PreloadPhantomCharacterForSkill", "PreloadFlows", "PreloadMp4s", "PreloadLinkResource", "PreloadFightDataTable" };
	}
}
