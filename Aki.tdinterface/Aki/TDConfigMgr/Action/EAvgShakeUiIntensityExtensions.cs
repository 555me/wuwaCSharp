using System;

namespace Aki.TDConfigMgr.Action;

public static class EAvgShakeUiIntensityExtensions
{
	public static string ToEnumString(this EAvgShakeUiIntensity value)
	{
		return value switch
		{
			EAvgShakeUiIntensity.Weak => "Weak", 
			EAvgShakeUiIntensity.Strong => "Strong", 
			_ => value.ToString(), 
		};
	}

	public static EAvgShakeUiIntensity FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAvgShakeUiIntensity 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAvgShakeUiIntensity value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAvgShakeUiIntensity.Weak;
			return false;
		}
		if (!(name == "Weak"))
		{
			if (name == "Strong")
			{
				value = EAvgShakeUiIntensity.Strong;
				return true;
			}
			value = EAvgShakeUiIntensity.Weak;
			return false;
		}
		value = EAvgShakeUiIntensity.Weak;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Weak", "Strong" };
	}

	public static EAvgShakeUiIntensity[] GetValues()
	{
		return new EAvgShakeUiIntensity[2]
		{
			EAvgShakeUiIntensity.Weak,
			EAvgShakeUiIntensity.Strong
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Weak", "Strong" };
	}
}
