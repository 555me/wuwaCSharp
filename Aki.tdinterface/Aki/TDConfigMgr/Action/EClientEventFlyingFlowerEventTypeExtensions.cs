using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientEventFlyingFlowerEventTypeExtensions
{
	public static string ToEnumString(this EClientEventFlyingFlowerEventType value)
	{
		if (value == EClientEventFlyingFlowerEventType.UpdateSubtitle)
		{
			return "UpdateSubtitle";
		}
		return value.ToString();
	}

	public static EClientEventFlyingFlowerEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientEventFlyingFlowerEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientEventFlyingFlowerEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientEventFlyingFlowerEventType.UpdateSubtitle;
			return false;
		}
		if (name == "UpdateSubtitle")
		{
			value = EClientEventFlyingFlowerEventType.UpdateSubtitle;
			return true;
		}
		value = EClientEventFlyingFlowerEventType.UpdateSubtitle;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "UpdateSubtitle" };
	}

	public static EClientEventFlyingFlowerEventType[] GetValues()
	{
		return new EClientEventFlyingFlowerEventType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "UpdateSubtitle" };
	}
}
