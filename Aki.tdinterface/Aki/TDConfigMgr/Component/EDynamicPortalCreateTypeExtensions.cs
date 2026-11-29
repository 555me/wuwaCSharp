using System;

namespace Aki.TDConfigMgr.Component;

public static class EDynamicPortalCreateTypeExtensions
{
	public static string ToEnumString(this EDynamicPortalCreateType value)
	{
		if (value == EDynamicPortalCreateType.Bullet)
		{
			return "Bullet";
		}
		return value.ToString();
	}

	public static EDynamicPortalCreateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDynamicPortalCreateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDynamicPortalCreateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDynamicPortalCreateType.Bullet;
			return false;
		}
		if (name == "Bullet")
		{
			value = EDynamicPortalCreateType.Bullet;
			return true;
		}
		value = EDynamicPortalCreateType.Bullet;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Bullet" };
	}

	public static EDynamicPortalCreateType[] GetValues()
	{
		return new EDynamicPortalCreateType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Bullet" };
	}
}
