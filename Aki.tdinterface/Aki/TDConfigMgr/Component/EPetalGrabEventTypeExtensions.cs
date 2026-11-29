using System;

namespace Aki.TDConfigMgr.Component;

public static class EPetalGrabEventTypeExtensions
{
	public static string ToEnumString(this EPetalGrabEventType value)
	{
		return value switch
		{
			EPetalGrabEventType.Grabbed => "Grabbed", 
			EPetalGrabEventType.Leave => "Leave", 
			_ => value.ToString(), 
		};
	}

	public static EPetalGrabEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPetalGrabEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPetalGrabEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPetalGrabEventType.Grabbed;
			return false;
		}
		if (!(name == "Grabbed"))
		{
			if (name == "Leave")
			{
				value = EPetalGrabEventType.Leave;
				return true;
			}
			value = EPetalGrabEventType.Grabbed;
			return false;
		}
		value = EPetalGrabEventType.Grabbed;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Grabbed", "Leave" };
	}

	public static EPetalGrabEventType[] GetValues()
	{
		return new EPetalGrabEventType[2]
		{
			EPetalGrabEventType.Grabbed,
			EPetalGrabEventType.Leave
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Grabbed", "Leave" };
	}
}
