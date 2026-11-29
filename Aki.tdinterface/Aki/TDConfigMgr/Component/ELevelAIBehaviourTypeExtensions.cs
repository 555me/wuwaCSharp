using System;

namespace Aki.TDConfigMgr.Component;

public static class ELevelAIBehaviourTypeExtensions
{
	public static string ToEnumString(this ELevelAIBehaviourType value)
	{
		return value switch
		{
			ELevelAIBehaviourType.Spline => "Spline", 
			ELevelAIBehaviourType.Actions => "Actions", 
			_ => value.ToString(), 
		};
	}

	public static ELevelAIBehaviourType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelAIBehaviourType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelAIBehaviourType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelAIBehaviourType.Spline;
			return false;
		}
		if (!(name == "Spline"))
		{
			if (name == "Actions")
			{
				value = ELevelAIBehaviourType.Actions;
				return true;
			}
			value = ELevelAIBehaviourType.Spline;
			return false;
		}
		value = ELevelAIBehaviourType.Spline;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Spline", "Actions" };
	}

	public static ELevelAIBehaviourType[] GetValues()
	{
		return new ELevelAIBehaviourType[2]
		{
			ELevelAIBehaviourType.Spline,
			ELevelAIBehaviourType.Actions
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Spline", "Actions" };
	}
}
