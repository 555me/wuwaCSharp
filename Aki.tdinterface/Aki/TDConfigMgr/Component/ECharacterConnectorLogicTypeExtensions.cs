using System;

namespace Aki.TDConfigMgr.Component;

public static class ECharacterConnectorLogicTypeExtensions
{
	public static string ToEnumString(this ECharacterConnectorLogicType value)
	{
		if (value == ECharacterConnectorLogicType.Range)
		{
			return "Range";
		}
		return value.ToString();
	}

	public static ECharacterConnectorLogicType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECharacterConnectorLogicType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECharacterConnectorLogicType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECharacterConnectorLogicType.Range;
			return false;
		}
		if (name == "Range")
		{
			value = ECharacterConnectorLogicType.Range;
			return true;
		}
		value = ECharacterConnectorLogicType.Range;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Range" };
	}

	public static ECharacterConnectorLogicType[] GetValues()
	{
		return new ECharacterConnectorLogicType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Range" };
	}
}
