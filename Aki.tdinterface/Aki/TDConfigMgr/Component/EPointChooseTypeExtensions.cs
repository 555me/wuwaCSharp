using System;

namespace Aki.TDConfigMgr.Component;

public static class EPointChooseTypeExtensions
{
	public static string ToEnumString(this EPointChooseType value)
	{
		if (value == EPointChooseType.SpawnMonsterPoint)
		{
			return "SpawnMonsterPoint";
		}
		return value.ToString();
	}

	public static EPointChooseType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPointChooseType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPointChooseType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPointChooseType.SpawnMonsterPoint;
			return false;
		}
		if (name == "SpawnMonsterPoint")
		{
			value = EPointChooseType.SpawnMonsterPoint;
			return true;
		}
		value = EPointChooseType.SpawnMonsterPoint;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SpawnMonsterPoint" };
	}

	public static EPointChooseType[] GetValues()
	{
		return new EPointChooseType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SpawnMonsterPoint" };
	}
}
