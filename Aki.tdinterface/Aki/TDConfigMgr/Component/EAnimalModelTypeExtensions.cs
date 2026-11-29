using System;

namespace Aki.TDConfigMgr.Component;

public static class EAnimalModelTypeExtensions
{
	public static string ToEnumString(this EAnimalModelType value)
	{
		if (value == EAnimalModelType.Mesh)
		{
			return "Mesh";
		}
		return value.ToString();
	}

	public static EAnimalModelType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAnimalModelType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAnimalModelType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAnimalModelType.Mesh;
			return false;
		}
		if (name == "Mesh")
		{
			value = EAnimalModelType.Mesh;
			return true;
		}
		value = EAnimalModelType.Mesh;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Mesh" };
	}

	public static EAnimalModelType[] GetValues()
	{
		return new EAnimalModelType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Mesh" };
	}
}
