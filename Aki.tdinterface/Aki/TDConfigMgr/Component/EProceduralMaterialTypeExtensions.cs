using System;

namespace Aki.TDConfigMgr.Component;

public static class EProceduralMaterialTypeExtensions
{
	public static string ToEnumString(this EProceduralMaterialType value)
	{
		if (value == EProceduralMaterialType.CustomPrimitiveData)
		{
			return "CustomPrimitiveData";
		}
		return value.ToString();
	}

	public static EProceduralMaterialType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EProceduralMaterialType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EProceduralMaterialType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EProceduralMaterialType.CustomPrimitiveData;
			return false;
		}
		if (name == "CustomPrimitiveData")
		{
			value = EProceduralMaterialType.CustomPrimitiveData;
			return true;
		}
		value = EProceduralMaterialType.CustomPrimitiveData;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CustomPrimitiveData" };
	}

	public static EProceduralMaterialType[] GetValues()
	{
		return new EProceduralMaterialType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CustomPrimitiveData" };
	}
}
