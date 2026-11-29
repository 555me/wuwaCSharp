using System;

namespace Aki.TDConfigMgr.Action;

public static class EVillageInfrBuildTypeExtensions
{
	public static string ToEnumString(this EVillageInfrBuildType value)
	{
		return value switch
		{
			EVillageInfrBuildType.Village => "Village", 
			EVillageInfrBuildType.Tree => "Tree", 
			_ => value.ToString(), 
		};
	}

	public static EVillageInfrBuildType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EVillageInfrBuildType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EVillageInfrBuildType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EVillageInfrBuildType.Village;
			return false;
		}
		if (!(name == "Village"))
		{
			if (name == "Tree")
			{
				value = EVillageInfrBuildType.Tree;
				return true;
			}
			value = EVillageInfrBuildType.Village;
			return false;
		}
		value = EVillageInfrBuildType.Village;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Village", "Tree" };
	}

	public static EVillageInfrBuildType[] GetValues()
	{
		return new EVillageInfrBuildType[2]
		{
			EVillageInfrBuildType.Village,
			EVillageInfrBuildType.Tree
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Village", "Tree" };
	}
}
