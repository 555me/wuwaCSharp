using System;

namespace Aki.TDConfigMgr.Action;

public static class EGamepadShakeAttenuationShapeExtensions
{
	public static string ToEnumString(this EGamepadShakeAttenuationShape value)
	{
		if (value == EGamepadShakeAttenuationShape.Sphere)
		{
			return "Sphere";
		}
		return value.ToString();
	}

	public static EGamepadShakeAttenuationShape FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EGamepadShakeAttenuationShape 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EGamepadShakeAttenuationShape value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EGamepadShakeAttenuationShape.Sphere;
			return false;
		}
		if (name == "Sphere")
		{
			value = EGamepadShakeAttenuationShape.Sphere;
			return true;
		}
		value = EGamepadShakeAttenuationShape.Sphere;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Sphere" };
	}

	public static EGamepadShakeAttenuationShape[] GetValues()
	{
		return new EGamepadShakeAttenuationShape[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Sphere" };
	}
}
