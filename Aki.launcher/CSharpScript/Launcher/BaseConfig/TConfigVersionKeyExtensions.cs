using System;

namespace CSharpScript.Launcher.BaseConfig;

public static class TConfigVersionKeyExtensions
{
	public static string ToEnumString(this TConfigVersionKey value)
	{
		return value switch
		{
			TConfigVersionKey.FsmVersion => "FsmVersion", 
			TConfigVersionKey.MiscVersion => "MiscVersion", 
			TConfigVersionKey.PublicJsonVersion => "PublicJsonVersion", 
			TConfigVersionKey.UniverseEditorVersion => "UniverseEditorVersion", 
			_ => value.ToString(), 
		};
	}

	public static TConfigVersionKey FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 TConfigVersionKey 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out TConfigVersionKey value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = TConfigVersionKey.FsmVersion;
			return false;
		}
		switch (name)
		{
		case "FsmVersion":
			value = TConfigVersionKey.FsmVersion;
			return true;
		case "MiscVersion":
			value = TConfigVersionKey.MiscVersion;
			return true;
		case "PublicJsonVersion":
			value = TConfigVersionKey.PublicJsonVersion;
			return true;
		case "UniverseEditorVersion":
			value = TConfigVersionKey.UniverseEditorVersion;
			return true;
		default:
			value = TConfigVersionKey.FsmVersion;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "FsmVersion", "MiscVersion", "PublicJsonVersion", "UniverseEditorVersion" };
	}

	public static TConfigVersionKey[] GetValues()
	{
		return new TConfigVersionKey[4]
		{
			TConfigVersionKey.FsmVersion,
			TConfigVersionKey.MiscVersion,
			TConfigVersionKey.PublicJsonVersion,
			TConfigVersionKey.UniverseEditorVersion
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "FsmVersion", "MiscVersion", "PublicJsonVersion", "UniverseEditorVersion" };
	}
}
