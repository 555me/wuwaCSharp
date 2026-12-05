using System;

namespace Aki.TDConfigMgr.Quest;

public static class EUseWeatherSwitchCheckTypeExtensions
{
	public static string ToEnumString(this EUseWeatherSwitchCheckType value)
	{
		return value switch
		{
			EUseWeatherSwitchCheckType.SpecifiedWeather => "SpecifiedWeather", 
			EUseWeatherSwitchCheckType.AnyWeather => "AnyWeather", 
			_ => value.ToString(), 
		};
	}

	public static EUseWeatherSwitchCheckType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUseWeatherSwitchCheckType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUseWeatherSwitchCheckType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUseWeatherSwitchCheckType.SpecifiedWeather;
			return false;
		}
		if (!(name == "SpecifiedWeather"))
		{
			if (name == "AnyWeather")
			{
				value = EUseWeatherSwitchCheckType.AnyWeather;
				return true;
			}
			value = EUseWeatherSwitchCheckType.SpecifiedWeather;
			return false;
		}
		value = EUseWeatherSwitchCheckType.SpecifiedWeather;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SpecifiedWeather", "AnyWeather" };
	}

	public static EUseWeatherSwitchCheckType[] GetValues()
	{
		return new EUseWeatherSwitchCheckType[2]
		{
			EUseWeatherSwitchCheckType.SpecifiedWeather,
			EUseWeatherSwitchCheckType.AnyWeather
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SpecifiedWeather", "AnyWeather" };
	}
}
