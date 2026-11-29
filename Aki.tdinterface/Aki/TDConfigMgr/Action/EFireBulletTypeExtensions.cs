using System;

namespace Aki.TDConfigMgr.Action;

public static class EFireBulletTypeExtensions
{
	public static string ToEnumString(this EFireBulletType value)
	{
		return value switch
		{
			EFireBulletType.TrackTarget => "TrackTarget", 
			EFireBulletType.ForwardFront => "ForwardFront", 
			EFireBulletType.TrackPosition => "TrackPosition", 
			_ => value.ToString(), 
		};
	}

	public static EFireBulletType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFireBulletType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFireBulletType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFireBulletType.TrackTarget;
			return false;
		}
		switch (name)
		{
		case "TrackTarget":
			value = EFireBulletType.TrackTarget;
			return true;
		case "ForwardFront":
			value = EFireBulletType.ForwardFront;
			return true;
		case "TrackPosition":
			value = EFireBulletType.TrackPosition;
			return true;
		default:
			value = EFireBulletType.TrackTarget;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "TrackTarget", "ForwardFront", "TrackPosition" };
	}

	public static EFireBulletType[] GetValues()
	{
		return new EFireBulletType[3]
		{
			EFireBulletType.TrackTarget,
			EFireBulletType.ForwardFront,
			EFireBulletType.TrackPosition
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "TrackTarget", "ForwardFront", "TrackPosition" };
	}
}
