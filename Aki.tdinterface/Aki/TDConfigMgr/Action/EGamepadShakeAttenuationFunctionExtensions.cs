using System;

namespace Aki.TDConfigMgr.Action;

public static class EGamepadShakeAttenuationFunctionExtensions
{
	public static string ToEnumString(this EGamepadShakeAttenuationFunction value)
	{
		return value switch
		{
			EGamepadShakeAttenuationFunction.Linear => "Linear", 
			EGamepadShakeAttenuationFunction.Logarithmic => "Logarithmic", 
			EGamepadShakeAttenuationFunction.Inverse => "Inverse", 
			EGamepadShakeAttenuationFunction.LogReverse => "LogReverse", 
			_ => value.ToString(), 
		};
	}

	public static EGamepadShakeAttenuationFunction FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGamepadShakeAttenuationFunction 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGamepadShakeAttenuationFunction value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGamepadShakeAttenuationFunction.Linear;
			return false;
		}
		switch (name)
		{
		case "Linear":
			value = EGamepadShakeAttenuationFunction.Linear;
			return true;
		case "Logarithmic":
			value = EGamepadShakeAttenuationFunction.Logarithmic;
			return true;
		case "Inverse":
			value = EGamepadShakeAttenuationFunction.Inverse;
			return true;
		case "LogReverse":
			value = EGamepadShakeAttenuationFunction.LogReverse;
			return true;
		default:
			value = EGamepadShakeAttenuationFunction.Linear;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Linear", "Logarithmic", "Inverse", "LogReverse" };
	}

	public static EGamepadShakeAttenuationFunction[] GetValues()
	{
		return new EGamepadShakeAttenuationFunction[4]
		{
			EGamepadShakeAttenuationFunction.Linear,
			EGamepadShakeAttenuationFunction.Logarithmic,
			EGamepadShakeAttenuationFunction.Inverse,
			EGamepadShakeAttenuationFunction.LogReverse
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Linear", "Logarithmic", "Inverse", "LogReverse" };
	}
}
