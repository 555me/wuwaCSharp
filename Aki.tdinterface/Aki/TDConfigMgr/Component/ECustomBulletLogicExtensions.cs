using System;

namespace Aki.TDConfigMgr.Component;

public static class ECustomBulletLogicExtensions
{
	public static string ToEnumString(this ECustomBulletLogic value)
	{
		if (value == ECustomBulletLogic.TrafficBullet)
		{
			return "TrafficBullet";
		}
		return value.ToString();
	}

	public static ECustomBulletLogic FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECustomBulletLogic 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECustomBulletLogic value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECustomBulletLogic.TrafficBullet;
			return false;
		}
		if (name == "TrafficBullet")
		{
			value = ECustomBulletLogic.TrafficBullet;
			return true;
		}
		value = ECustomBulletLogic.TrafficBullet;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TrafficBullet" };
	}

	public static ECustomBulletLogic[] GetValues()
	{
		return new ECustomBulletLogic[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TrafficBullet" };
	}
}
