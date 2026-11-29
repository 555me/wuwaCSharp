using System;

namespace Aki.TDConfigMgr.Action;

public static class ESplineMoveConfigTypeExtensions
{
	public static string ToEnumString(this ESplineMoveConfigType value)
	{
		return value switch
		{
			ESplineMoveConfigType.Open => "Open", 
			ESplineMoveConfigType.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static ESplineMoveConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineMoveConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineMoveConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineMoveConfigType.Open;
			return false;
		}
		if (!(name == "Open"))
		{
			if (name == "Close")
			{
				value = ESplineMoveConfigType.Close;
				return true;
			}
			value = ESplineMoveConfigType.Open;
			return false;
		}
		value = ESplineMoveConfigType.Open;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Open", "Close" };
	}

	public static ESplineMoveConfigType[] GetValues()
	{
		return new ESplineMoveConfigType[2]
		{
			ESplineMoveConfigType.Open,
			ESplineMoveConfigType.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Open", "Close" };
	}
}
