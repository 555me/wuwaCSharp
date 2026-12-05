using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESaveConfigExtensions
{
	public static string ToEnumString(this ESaveConfig value)
	{
		return value switch
		{
			ESaveConfig.SaveNew => "SaveNew", 
			ESaveConfig.SavePoint => "SavePoint", 
			_ => value.ToString(), 
		};
	}

	public static ESaveConfig FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESaveConfig 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESaveConfig value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESaveConfig.SaveNew;
			return false;
		}
		if (!(name == "SaveNew"))
		{
			if (name == "SavePoint")
			{
				value = ESaveConfig.SavePoint;
				return true;
			}
			value = ESaveConfig.SaveNew;
			return false;
		}
		value = ESaveConfig.SaveNew;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "SaveNew", "SavePoint" };
	}

	public static ESaveConfig[] GetValues()
	{
		return new ESaveConfig[2]
		{
			ESaveConfig.SaveNew,
			ESaveConfig.SavePoint
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "SaveNew", "SavePoint" };
	}
}
