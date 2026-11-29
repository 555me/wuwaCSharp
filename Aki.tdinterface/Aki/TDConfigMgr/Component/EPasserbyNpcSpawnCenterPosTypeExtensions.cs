using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcSpawnCenterPosTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcSpawnCenterPosType value)
	{
		if (value == EPasserbyNpcSpawnCenterPosType.Self)
		{
			return "Self";
		}
		return value.ToString();
	}

	public static EPasserbyNpcSpawnCenterPosType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcSpawnCenterPosType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcSpawnCenterPosType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcSpawnCenterPosType.Self;
			return false;
		}
		if (name == "Self")
		{
			value = EPasserbyNpcSpawnCenterPosType.Self;
			return true;
		}
		value = EPasserbyNpcSpawnCenterPosType.Self;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Self" };
	}

	public static EPasserbyNpcSpawnCenterPosType[] GetValues()
	{
		return new EPasserbyNpcSpawnCenterPosType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Self" };
	}
}
