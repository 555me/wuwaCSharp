using System;

namespace CSharpScript.Launcher.BaseConfig;

public static class TBuildInfoKeyExtensions
{
	public static string ToEnumString(this TBuildInfoKey value)
	{
		return value switch
		{
			TBuildInfoKey.BuildId => "BuildId", 
			TBuildInfoKey.Changelist => "Changelist", 
			TBuildInfoKey.JSDebugId => "JSDebugId", 
			TBuildInfoKey.PatchVersion => "PatchVersion", 
			TBuildInfoKey.Stream => "Stream", 
			TBuildInfoKey.WaterMask => "WaterMask", 
			_ => value.ToString(), 
		};
	}

	public static TBuildInfoKey FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TBuildInfoKey 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TBuildInfoKey value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TBuildInfoKey.BuildId;
			return false;
		}
		switch (name)
		{
		case "BuildId":
			value = TBuildInfoKey.BuildId;
			return true;
		case "Changelist":
			value = TBuildInfoKey.Changelist;
			return true;
		case "JSDebugId":
			value = TBuildInfoKey.JSDebugId;
			return true;
		case "PatchVersion":
			value = TBuildInfoKey.PatchVersion;
			return true;
		case "Stream":
			value = TBuildInfoKey.Stream;
			return true;
		case "WaterMask":
			value = TBuildInfoKey.WaterMask;
			return true;
		default:
			value = TBuildInfoKey.BuildId;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "BuildId", "Changelist", "JSDebugId", "PatchVersion", "Stream", "WaterMask" };
	}

	public static TBuildInfoKey[] GetValues()
	{
		return new TBuildInfoKey[6]
		{
			TBuildInfoKey.BuildId,
			TBuildInfoKey.Changelist,
			TBuildInfoKey.JSDebugId,
			TBuildInfoKey.PatchVersion,
			TBuildInfoKey.Stream,
			TBuildInfoKey.WaterMask
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "BuildId", "Changelist", "JSDebugId", "PatchVersion", "Stream", "WaterMask" };
	}
}
