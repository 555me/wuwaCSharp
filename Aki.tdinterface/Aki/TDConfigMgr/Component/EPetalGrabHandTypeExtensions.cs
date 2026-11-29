using System;

namespace Aki.TDConfigMgr.Component;

public static class EPetalGrabHandTypeExtensions
{
	public static string ToEnumString(this EPetalGrabHandType value)
	{
		return value switch
		{
			EPetalGrabHandType.LeftHand => "LeftHand", 
			EPetalGrabHandType.RightHand => "RightHand", 
			EPetalGrabHandType.BothHands => "BothHands", 
			_ => value.ToString(), 
		};
	}

	public static EPetalGrabHandType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPetalGrabHandType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPetalGrabHandType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPetalGrabHandType.LeftHand;
			return false;
		}
		switch (name)
		{
		case "LeftHand":
			value = EPetalGrabHandType.LeftHand;
			return true;
		case "RightHand":
			value = EPetalGrabHandType.RightHand;
			return true;
		case "BothHands":
			value = EPetalGrabHandType.BothHands;
			return true;
		default:
			value = EPetalGrabHandType.LeftHand;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LeftHand", "RightHand", "BothHands" };
	}

	public static EPetalGrabHandType[] GetValues()
	{
		return new EPetalGrabHandType[3]
		{
			EPetalGrabHandType.LeftHand,
			EPetalGrabHandType.RightHand,
			EPetalGrabHandType.BothHands
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LeftHand", "RightHand", "BothHands" };
	}
}
