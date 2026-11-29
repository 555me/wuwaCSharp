using System;

namespace Aki.TDConfigMgr.Action;

public static class EInfrActivityBuildStageTypeExtensions
{
	public static string ToEnumString(this EInfrActivityBuildStageType value)
	{
		return value switch
		{
			EInfrActivityBuildStageType.Infrastructure => "Infrastructure", 
			EInfrActivityBuildStageType.Road => "Road", 
			_ => value.ToString(), 
		};
	}

	public static EInfrActivityBuildStageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInfrActivityBuildStageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInfrActivityBuildStageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInfrActivityBuildStageType.Infrastructure;
			return false;
		}
		if (!(name == "Infrastructure"))
		{
			if (name == "Road")
			{
				value = EInfrActivityBuildStageType.Road;
				return true;
			}
			value = EInfrActivityBuildStageType.Infrastructure;
			return false;
		}
		value = EInfrActivityBuildStageType.Infrastructure;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Infrastructure", "Road" };
	}

	public static EInfrActivityBuildStageType[] GetValues()
	{
		return new EInfrActivityBuildStageType[2]
		{
			EInfrActivityBuildStageType.Infrastructure,
			EInfrActivityBuildStageType.Road
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Infrastructure", "Road" };
	}
}
