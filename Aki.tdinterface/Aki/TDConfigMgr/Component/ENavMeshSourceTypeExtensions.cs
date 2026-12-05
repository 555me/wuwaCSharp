using System;

namespace Aki.TDConfigMgr.Component;

public static class ENavMeshSourceTypeExtensions
{
	public static string ToEnumString(this ENavMeshSourceType value)
	{
		if (value == ENavMeshSourceType.AkiEntitySource)
		{
			return "AkiEntitySource";
		}
		return value.ToString();
	}

	public static ENavMeshSourceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENavMeshSourceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENavMeshSourceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENavMeshSourceType.AkiEntitySource;
			return false;
		}
		if (name == "AkiEntitySource")
		{
			value = ENavMeshSourceType.AkiEntitySource;
			return true;
		}
		value = ENavMeshSourceType.AkiEntitySource;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "AkiEntitySource" };
	}

	public static ENavMeshSourceType[] GetValues()
	{
		return new ENavMeshSourceType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "AkiEntitySource" };
	}
}
