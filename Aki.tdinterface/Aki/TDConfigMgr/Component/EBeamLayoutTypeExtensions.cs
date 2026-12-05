using System;

namespace Aki.TDConfigMgr.Component;

public static class EBeamLayoutTypeExtensions
{
	public static string ToEnumString(this EBeamLayoutType value)
	{
		if (value == EBeamLayoutType.BeamWall)
		{
			return "BeamWall";
		}
		return value.ToString();
	}

	public static EBeamLayoutType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EBeamLayoutType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EBeamLayoutType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EBeamLayoutType.BeamWall;
			return false;
		}
		if (name == "BeamWall")
		{
			value = EBeamLayoutType.BeamWall;
			return true;
		}
		value = EBeamLayoutType.BeamWall;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BeamWall" };
	}

	public static EBeamLayoutType[] GetValues()
	{
		return new EBeamLayoutType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BeamWall" };
	}
}
