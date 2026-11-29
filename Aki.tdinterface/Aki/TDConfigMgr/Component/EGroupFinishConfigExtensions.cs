using System;

namespace Aki.TDConfigMgr.Component;

public static class EGroupFinishConfigExtensions
{
	public static string ToEnumString(this EGroupFinishConfig value)
	{
		return value switch
		{
			EGroupFinishConfig.Silence => "Silence", 
			EGroupFinishConfig.Destroy => "Destroy", 
			_ => value.ToString(), 
		};
	}

	public static EGroupFinishConfig FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGroupFinishConfig 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGroupFinishConfig value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGroupFinishConfig.Silence;
			return false;
		}
		if (!(name == "Silence"))
		{
			if (name == "Destroy")
			{
				value = EGroupFinishConfig.Destroy;
				return true;
			}
			value = EGroupFinishConfig.Silence;
			return false;
		}
		value = EGroupFinishConfig.Silence;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Silence", "Destroy" };
	}

	public static EGroupFinishConfig[] GetValues()
	{
		return new EGroupFinishConfig[2]
		{
			EGroupFinishConfig.Silence,
			EGroupFinishConfig.Destroy
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Silence", "Destroy" };
	}
}
