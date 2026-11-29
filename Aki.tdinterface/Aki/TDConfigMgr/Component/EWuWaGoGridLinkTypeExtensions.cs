using System;

namespace Aki.TDConfigMgr.Component;

public static class EWuWaGoGridLinkTypeExtensions
{
	public static string ToEnumString(this EWuWaGoGridLinkType value)
	{
		return value switch
		{
			EWuWaGoGridLinkType.EmptyGrid => "EmptyGrid", 
			EWuWaGoGridLinkType.SingleLinkGrid => "SingleLinkGrid", 
			EWuWaGoGridLinkType.RightAngleLinkGrid => "RightAngleLinkGrid", 
			EWuWaGoGridLinkType.ThreeLinkGrid => "ThreeLinkGrid", 
			EWuWaGoGridLinkType.StraightLinkGrid => "StraightLinkGrid", 
			EWuWaGoGridLinkType.AllLinkGrid => "AllLinkGrid", 
			_ => value.ToString(), 
		};
	}

	public static EWuWaGoGridLinkType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWuWaGoGridLinkType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWuWaGoGridLinkType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWuWaGoGridLinkType.EmptyGrid;
			return false;
		}
		switch (name)
		{
		case "EmptyGrid":
			value = EWuWaGoGridLinkType.EmptyGrid;
			return true;
		case "SingleLinkGrid":
			value = EWuWaGoGridLinkType.SingleLinkGrid;
			return true;
		case "RightAngleLinkGrid":
			value = EWuWaGoGridLinkType.RightAngleLinkGrid;
			return true;
		case "ThreeLinkGrid":
			value = EWuWaGoGridLinkType.ThreeLinkGrid;
			return true;
		case "StraightLinkGrid":
			value = EWuWaGoGridLinkType.StraightLinkGrid;
			return true;
		case "AllLinkGrid":
			value = EWuWaGoGridLinkType.AllLinkGrid;
			return true;
		default:
			value = EWuWaGoGridLinkType.EmptyGrid;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "EmptyGrid", "SingleLinkGrid", "RightAngleLinkGrid", "ThreeLinkGrid", "StraightLinkGrid", "AllLinkGrid" };
	}

	public static EWuWaGoGridLinkType[] GetValues()
	{
		return new EWuWaGoGridLinkType[6]
		{
			EWuWaGoGridLinkType.EmptyGrid,
			EWuWaGoGridLinkType.SingleLinkGrid,
			EWuWaGoGridLinkType.RightAngleLinkGrid,
			EWuWaGoGridLinkType.ThreeLinkGrid,
			EWuWaGoGridLinkType.StraightLinkGrid,
			EWuWaGoGridLinkType.AllLinkGrid
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "EmptyGrid", "SingleLinkGrid", "RightAngleLinkGrid", "ThreeLinkGrid", "StraightLinkGrid", "AllLinkGrid" };
	}
}
