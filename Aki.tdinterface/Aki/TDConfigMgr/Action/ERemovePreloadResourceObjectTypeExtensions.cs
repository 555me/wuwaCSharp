using System;

namespace Aki.TDConfigMgr.Action;

public static class ERemovePreloadResourceObjectTypeExtensions
{
	public static string ToEnumString(this ERemovePreloadResourceObjectType value)
	{
		return value switch
		{
			ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter => "RemovePreloadResourceTrialCharacter", 
			ERemovePreloadResourceObjectType.RemovePreloadResourcePhantomCharacter => "RemovePreloadResourcePhantomCharacter", 
			ERemovePreloadResourceObjectType.RemovePreloadLinkResource => "RemovePreloadLinkResource", 
			ERemovePreloadResourceObjectType.RemovePreloadFlows => "RemovePreloadFlows", 
			ERemovePreloadResourceObjectType.RemovePreloadFightDataTable => "RemovePreloadFightDataTable", 
			_ => value.ToString(), 
		};
	}

	public static ERemovePreloadResourceObjectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERemovePreloadResourceObjectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERemovePreloadResourceObjectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			return false;
		}
		switch (name)
		{
		case "RemovePreloadResourceTrialCharacter":
			value = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			return true;
		case "RemovePreloadResourcePhantomCharacter":
			value = ERemovePreloadResourceObjectType.RemovePreloadResourcePhantomCharacter;
			return true;
		case "RemovePreloadLinkResource":
			value = ERemovePreloadResourceObjectType.RemovePreloadLinkResource;
			return true;
		case "RemovePreloadFlows":
			value = ERemovePreloadResourceObjectType.RemovePreloadFlows;
			return true;
		case "RemovePreloadFightDataTable":
			value = ERemovePreloadResourceObjectType.RemovePreloadFightDataTable;
			return true;
		default:
			value = ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "RemovePreloadResourceTrialCharacter", "RemovePreloadResourcePhantomCharacter", "RemovePreloadLinkResource", "RemovePreloadFlows", "RemovePreloadFightDataTable" };
	}

	public static ERemovePreloadResourceObjectType[] GetValues()
	{
		return new ERemovePreloadResourceObjectType[5]
		{
			ERemovePreloadResourceObjectType.RemovePreloadResourceTrialCharacter,
			ERemovePreloadResourceObjectType.RemovePreloadResourcePhantomCharacter,
			ERemovePreloadResourceObjectType.RemovePreloadLinkResource,
			ERemovePreloadResourceObjectType.RemovePreloadFlows,
			ERemovePreloadResourceObjectType.RemovePreloadFightDataTable
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "RemovePreloadResourceTrialCharacter", "RemovePreloadResourcePhantomCharacter", "RemovePreloadLinkResource", "RemovePreloadFlows", "RemovePreloadFightDataTable" };
	}
}
