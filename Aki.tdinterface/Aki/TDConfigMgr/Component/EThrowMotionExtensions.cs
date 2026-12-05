using System;

namespace Aki.TDConfigMgr.Component;

public static class EThrowMotionExtensions
{
	public static string ToEnumString(this EThrowMotion value)
	{
		return value switch
		{
			EThrowMotion.Projectile => "Projectile", 
			EThrowMotion.Circumnutation => "Circumnutation", 
			EThrowMotion.TrackTarget => "TrackTarget", 
			EThrowMotion.Levitate => "Levitate", 
			EThrowMotion.FreeFall => "FreeFall", 
			_ => value.ToString(), 
		};
	}

	public static EThrowMotion FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EThrowMotion 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EThrowMotion value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EThrowMotion.Projectile;
			return false;
		}
		switch (name)
		{
		case "Projectile":
			value = EThrowMotion.Projectile;
			return true;
		case "Circumnutation":
			value = EThrowMotion.Circumnutation;
			return true;
		case "TrackTarget":
			value = EThrowMotion.TrackTarget;
			return true;
		case "Levitate":
			value = EThrowMotion.Levitate;
			return true;
		case "FreeFall":
			value = EThrowMotion.FreeFall;
			return true;
		default:
			value = EThrowMotion.Projectile;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Projectile", "Circumnutation", "TrackTarget", "Levitate", "FreeFall" };
	}

	public static EThrowMotion[] GetValues()
	{
		return new EThrowMotion[5]
		{
			EThrowMotion.Projectile,
			EThrowMotion.Circumnutation,
			EThrowMotion.TrackTarget,
			EThrowMotion.Levitate,
			EThrowMotion.FreeFall
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Projectile", "Circumnutation", "TrackTarget", "Levitate", "FreeFall" };
	}
}
