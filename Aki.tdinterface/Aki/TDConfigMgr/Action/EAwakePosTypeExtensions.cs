using System;

namespace Aki.TDConfigMgr.Action;

public static class EAwakePosTypeExtensions
{
	public static string ToEnumString(this EAwakePosType value)
	{
		if (value == EAwakePosType.TransformVar)
		{
			return "TransformVar";
		}
		return value.ToString();
	}

	public static EAwakePosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAwakePosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAwakePosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAwakePosType.TransformVar;
			return false;
		}
		if (name == "TransformVar")
		{
			value = EAwakePosType.TransformVar;
			return true;
		}
		value = EAwakePosType.TransformVar;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TransformVar" };
	}

	public static EAwakePosType[] GetValues()
	{
		return new EAwakePosType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TransformVar" };
	}
}
