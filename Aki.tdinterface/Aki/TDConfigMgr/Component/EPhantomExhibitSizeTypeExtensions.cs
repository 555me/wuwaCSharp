using System;

namespace Aki.TDConfigMgr.Component;

public static class EPhantomExhibitSizeTypeExtensions
{
	public static string ToEnumString(this EPhantomExhibitSizeType value)
	{
		return value switch
		{
			EPhantomExhibitSizeType.Small => "Small", 
			EPhantomExhibitSizeType.Big => "Medium", 
			EPhantomExhibitSizeType.Huge => "Huge", 
			_ => value.ToString(), 
		};
	}

	public static EPhantomExhibitSizeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPhantomExhibitSizeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPhantomExhibitSizeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPhantomExhibitSizeType.Small;
			return false;
		}
		switch (name)
		{
		case "Small":
			value = EPhantomExhibitSizeType.Small;
			return true;
		case "Medium":
			value = EPhantomExhibitSizeType.Big;
			return true;
		case "Huge":
			value = EPhantomExhibitSizeType.Huge;
			return true;
		default:
			value = EPhantomExhibitSizeType.Small;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Small", "Medium", "Huge" };
	}

	public static EPhantomExhibitSizeType[] GetValues()
	{
		return new EPhantomExhibitSizeType[3]
		{
			EPhantomExhibitSizeType.Small,
			EPhantomExhibitSizeType.Big,
			EPhantomExhibitSizeType.Huge
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Small", "Big", "Huge" };
	}
}
