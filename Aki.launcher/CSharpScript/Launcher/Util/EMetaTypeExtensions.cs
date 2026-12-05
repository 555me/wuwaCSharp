using System;

namespace CSharpScript.Launcher.Util;

public static class EMetaTypeExtensions
{
	public static string ToEnumString(this EMetaType value)
	{
		return value switch
		{
			EMetaType.Map => "___Map___", 
			EMetaType.Set => "___Set___", 
			_ => value.ToString(), 
		};
	}

	public static EMetaType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMetaType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMetaType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMetaType.Map;
			return false;
		}
		if (!(name == "___Map___"))
		{
			if (name == "___Set___")
			{
				value = EMetaType.Set;
				return true;
			}
			value = EMetaType.Map;
			return false;
		}
		value = EMetaType.Map;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "___Map___", "___Set___" };
	}

	public static EMetaType[] GetValues()
	{
		return new EMetaType[2]
		{
			EMetaType.Map,
			EMetaType.Set
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Map", "Set" };
	}
}
