using System;

namespace CSharpScript.Game.Module.ActivityCommonRootView;

public static class ECommonChildViewNameExtensions
{
	public static string ToEnumString(this ECommonChildViewName value)
	{
		return value switch
		{
			ECommonChildViewName.SolarSchoolMain => "SolarSchoolMain", 
			ECommonChildViewName.SolarSchoolLocation => "SolarSchoolLocation", 
			ECommonChildViewName.SolarSchoolVisualNovel => "SolarSchoolVisualNovel", 
			ECommonChildViewName.SolarSchoolMap => "SolarSchoolMap", 
			ECommonChildViewName.SolarSchoolQuest => "SolarSchoolQuest", 
			ECommonChildViewName.SolarSchoolBehaviorExecute => "SolarSchoolBehaviorExecute", 
			_ => value.ToString(), 
		};
	}

	public static ECommonChildViewName FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECommonChildViewName 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECommonChildViewName value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECommonChildViewName.SolarSchoolMain;
			return false;
		}
		switch (name)
		{
		case "SolarSchoolMain":
			value = ECommonChildViewName.SolarSchoolMain;
			return true;
		case "SolarSchoolLocation":
			value = ECommonChildViewName.SolarSchoolLocation;
			return true;
		case "SolarSchoolVisualNovel":
			value = ECommonChildViewName.SolarSchoolVisualNovel;
			return true;
		case "SolarSchoolMap":
			value = ECommonChildViewName.SolarSchoolMap;
			return true;
		case "SolarSchoolQuest":
			value = ECommonChildViewName.SolarSchoolQuest;
			return true;
		case "SolarSchoolBehaviorExecute":
			value = ECommonChildViewName.SolarSchoolBehaviorExecute;
			return true;
		default:
			value = ECommonChildViewName.SolarSchoolMain;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "SolarSchoolMain", "SolarSchoolLocation", "SolarSchoolVisualNovel", "SolarSchoolMap", "SolarSchoolQuest", "SolarSchoolBehaviorExecute" };
	}

	public static ECommonChildViewName[] GetValues()
	{
		return new ECommonChildViewName[6]
		{
			ECommonChildViewName.SolarSchoolMain,
			ECommonChildViewName.SolarSchoolLocation,
			ECommonChildViewName.SolarSchoolVisualNovel,
			ECommonChildViewName.SolarSchoolMap,
			ECommonChildViewName.SolarSchoolQuest,
			ECommonChildViewName.SolarSchoolBehaviorExecute
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "SolarSchoolMain", "SolarSchoolLocation", "SolarSchoolVisualNovel", "SolarSchoolMap", "SolarSchoolQuest", "SolarSchoolBehaviorExecute" };
	}
}
