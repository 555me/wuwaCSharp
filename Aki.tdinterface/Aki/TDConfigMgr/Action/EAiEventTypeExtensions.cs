using System;

namespace Aki.TDConfigMgr.Action;

public static class EAiEventTypeExtensions
{
	public static string ToEnumString(this EAiEventType value)
	{
		return value switch
		{
			EAiEventType.CatAndDogPlayFlow => "CatAndDogPlayFlow", 
			EAiEventType.AnimalStandUp => "AnimalStandUp", 
			EAiEventType.AnimalSitDown => "AnimalSitDown", 
			EAiEventType.AnimalRandomAction => "AnimalRandomAction", 
			_ => value.ToString(), 
		};
	}

	public static EAiEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAiEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAiEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAiEventType.CatAndDogPlayFlow;
			return false;
		}
		switch (name)
		{
		case "CatAndDogPlayFlow":
			value = EAiEventType.CatAndDogPlayFlow;
			return true;
		case "AnimalStandUp":
			value = EAiEventType.AnimalStandUp;
			return true;
		case "AnimalSitDown":
			value = EAiEventType.AnimalSitDown;
			return true;
		case "AnimalRandomAction":
			value = EAiEventType.AnimalRandomAction;
			return true;
		default:
			value = EAiEventType.CatAndDogPlayFlow;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "CatAndDogPlayFlow", "AnimalStandUp", "AnimalSitDown", "AnimalRandomAction" };
	}

	public static EAiEventType[] GetValues()
	{
		return new EAiEventType[4]
		{
			EAiEventType.CatAndDogPlayFlow,
			EAiEventType.AnimalStandUp,
			EAiEventType.AnimalSitDown,
			EAiEventType.AnimalRandomAction
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "CatAndDogPlayFlow", "AnimalStandUp", "AnimalSitDown", "AnimalRandomAction" };
	}
}
