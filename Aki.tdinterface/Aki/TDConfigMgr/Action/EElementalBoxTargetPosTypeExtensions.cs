using System;

namespace Aki.TDConfigMgr.Action;

public static class EElementalBoxTargetPosTypeExtensions
{
	public static string ToEnumString(this EElementalBoxTargetPosType value)
	{
		return value switch
		{
			EElementalBoxTargetPosType.PrefabElementalBoxTargetPos => "PrefabElementalBoxTargetPos", 
			EElementalBoxTargetPosType.RelativePos => "RelativePos", 
			_ => value.ToString(), 
		};
	}

	public static EElementalBoxTargetPosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EElementalBoxTargetPosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EElementalBoxTargetPosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			return false;
		}
		if (!(name == "PrefabElementalBoxTargetPos"))
		{
			if (name == "RelativePos")
			{
				value = EElementalBoxTargetPosType.RelativePos;
				return true;
			}
			value = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
			return false;
		}
		value = EElementalBoxTargetPosType.PrefabElementalBoxTargetPos;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "PrefabElementalBoxTargetPos", "RelativePos" };
	}

	public static EElementalBoxTargetPosType[] GetValues()
	{
		return new EElementalBoxTargetPosType[2]
		{
			EElementalBoxTargetPosType.PrefabElementalBoxTargetPos,
			EElementalBoxTargetPosType.RelativePos
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "PrefabElementalBoxTargetPos", "RelativePos" };
	}
}
