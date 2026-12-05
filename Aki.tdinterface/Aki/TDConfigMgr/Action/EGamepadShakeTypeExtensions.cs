using System;

namespace Aki.TDConfigMgr.Action;

public static class EGamepadShakeTypeExtensions
{
	public static string ToEnumString(this EGamepadShakeType value)
	{
		return value switch
		{
			EGamepadShakeType.Onetime => "Onetime", 
			EGamepadShakeType.Continual => "Continual", 
			EGamepadShakeType.Attenuated => "Attenuated", 
			EGamepadShakeType.Mp4 => "Mp4", 
			_ => value.ToString(), 
		};
	}

	public static EGamepadShakeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGamepadShakeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGamepadShakeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGamepadShakeType.Onetime;
			return false;
		}
		switch (name)
		{
		case "Onetime":
			value = EGamepadShakeType.Onetime;
			return true;
		case "Continual":
			value = EGamepadShakeType.Continual;
			return true;
		case "Attenuated":
			value = EGamepadShakeType.Attenuated;
			return true;
		case "Mp4":
			value = EGamepadShakeType.Mp4;
			return true;
		default:
			value = EGamepadShakeType.Onetime;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Onetime", "Continual", "Attenuated", "Mp4" };
	}

	public static EGamepadShakeType[] GetValues()
	{
		return new EGamepadShakeType[4]
		{
			EGamepadShakeType.Onetime,
			EGamepadShakeType.Continual,
			EGamepadShakeType.Attenuated,
			EGamepadShakeType.Mp4
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Onetime", "Continual", "Attenuated", "Mp4" };
	}
}
