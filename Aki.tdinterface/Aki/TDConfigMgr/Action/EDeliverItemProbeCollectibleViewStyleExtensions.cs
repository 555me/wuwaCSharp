using System;

namespace Aki.TDConfigMgr.Action;

public static class EDeliverItemProbeCollectibleViewStyleExtensions
{
	public static string ToEnumString(this EDeliverItemProbeCollectibleViewStyle value)
	{
		if (value == EDeliverItemProbeCollectibleViewStyle.HandInItemStyle)
		{
			return "HandInItemStyle";
		}
		return value.ToString();
	}

	public static EDeliverItemProbeCollectibleViewStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDeliverItemProbeCollectibleViewStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDeliverItemProbeCollectibleViewStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
			return false;
		}
		if (name == "HandInItemStyle")
		{
			value = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
			return true;
		}
		value = EDeliverItemProbeCollectibleViewStyle.HandInItemStyle;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "HandInItemStyle" };
	}

	public static EDeliverItemProbeCollectibleViewStyle[] GetValues()
	{
		return new EDeliverItemProbeCollectibleViewStyle[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "HandInItemStyle" };
	}
}
