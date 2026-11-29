using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpawnConfigTypeExtensions
{
	public static string ToEnumString(this ESpawnConfigType value)
	{
		if (value == ESpawnConfigType.TemplateMatrix)
		{
			return "TemplateMatrix";
		}
		return value.ToString();
	}

	public static ESpawnConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpawnConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpawnConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpawnConfigType.TemplateMatrix;
			return false;
		}
		if (name == "TemplateMatrix")
		{
			value = ESpawnConfigType.TemplateMatrix;
			return true;
		}
		value = ESpawnConfigType.TemplateMatrix;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TemplateMatrix" };
	}

	public static ESpawnConfigType[] GetValues()
	{
		return new ESpawnConfigType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TemplateMatrix" };
	}
}
