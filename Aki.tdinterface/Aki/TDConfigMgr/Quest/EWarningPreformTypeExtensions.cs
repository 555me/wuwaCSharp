using System;

namespace Aki.TDConfigMgr.Quest;

public static class EWarningPreformTypeExtensions
{
	public static string ToEnumString(this EWarningPreformType value)
	{
		return value switch
		{
			EWarningPreformType.FadeInScreen => "FadeInScreen", 
			EWarningPreformType.ActivateStateRecordEntity => "ActivateStateRecordEntity", 
			_ => value.ToString(), 
		};
	}

	public static EWarningPreformType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWarningPreformType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWarningPreformType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWarningPreformType.FadeInScreen;
			return false;
		}
		if (!(name == "FadeInScreen"))
		{
			if (name == "ActivateStateRecordEntity")
			{
				value = EWarningPreformType.ActivateStateRecordEntity;
				return true;
			}
			value = EWarningPreformType.FadeInScreen;
			return false;
		}
		value = EWarningPreformType.FadeInScreen;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "FadeInScreen", "ActivateStateRecordEntity" };
	}

	public static EWarningPreformType[] GetValues()
	{
		return new EWarningPreformType[2]
		{
			EWarningPreformType.FadeInScreen,
			EWarningPreformType.ActivateStateRecordEntity
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "FadeInScreen", "ActivateStateRecordEntity" };
	}
}
