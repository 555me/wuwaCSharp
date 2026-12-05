using System;

namespace Aki.TDConfigMgr.Component;

public static class EConnectorLogicTypeExtensions
{
	public static string ToEnumString(this EConnectorLogicType value)
	{
		return value switch
		{
			EConnectorLogicType.Range => "Range", 
			EConnectorLogicType.PointToPointPathAdvance => "PointToPointPathAdvance", 
			_ => value.ToString(), 
		};
	}

	public static EConnectorLogicType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EConnectorLogicType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EConnectorLogicType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EConnectorLogicType.Range;
			return false;
		}
		if (!(name == "Range"))
		{
			if (name == "PointToPointPathAdvance")
			{
				value = EConnectorLogicType.PointToPointPathAdvance;
				return true;
			}
			value = EConnectorLogicType.Range;
			return false;
		}
		value = EConnectorLogicType.Range;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Range", "PointToPointPathAdvance" };
	}

	public static EConnectorLogicType[] GetValues()
	{
		return new EConnectorLogicType[2]
		{
			EConnectorLogicType.Range,
			EConnectorLogicType.PointToPointPathAdvance
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Range", "PointToPointPathAdvance" };
	}
}
