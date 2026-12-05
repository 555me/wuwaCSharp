using System;

namespace Aki.TDConfigMgr.Action;

public static class ESystemFunctionExtensions
{
	public static string ToEnumString(this ESystemFunction value)
	{
		if (value == ESystemFunction.BuyGoods)
		{
			return "BuyGoods";
		}
		return value.ToString();
	}

	public static ESystemFunction FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESystemFunction 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESystemFunction value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESystemFunction.BuyGoods;
			return false;
		}
		if (name == "BuyGoods")
		{
			value = ESystemFunction.BuyGoods;
			return true;
		}
		value = ESystemFunction.BuyGoods;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BuyGoods" };
	}

	public static ESystemFunction[] GetValues()
	{
		return new ESystemFunction[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BuyGoods" };
	}
}
