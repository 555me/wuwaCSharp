using System;

namespace Aki.TDConfigMgr.Component;

public static class ENpcModelTypeExtensions
{
	public static string ToEnumString(this ENpcModelType value)
	{
		return value switch
		{
			ENpcModelType.Mesh => "Mesh", 
			ENpcModelType.Da => "Da", 
			ENpcModelType.CombineDa => "CombineDa", 
			_ => value.ToString(), 
		};
	}

	public static ENpcModelType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENpcModelType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENpcModelType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENpcModelType.Mesh;
			return false;
		}
		switch (name)
		{
		case "Mesh":
			value = ENpcModelType.Mesh;
			return true;
		case "Da":
			value = ENpcModelType.Da;
			return true;
		case "CombineDa":
			value = ENpcModelType.CombineDa;
			return true;
		default:
			value = ENpcModelType.Mesh;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Mesh", "Da", "CombineDa" };
	}

	public static ENpcModelType[] GetValues()
	{
		return new ENpcModelType[3]
		{
			ENpcModelType.Mesh,
			ENpcModelType.Da,
			ENpcModelType.CombineDa
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Mesh", "Da", "CombineDa" };
	}
}
