using System;

namespace Aki.TDConfigMgr.Action;

public static class EClientEventUiTypeExtensions
{
	public static string ToEnumString(this EClientEventUiType value)
	{
		return value switch
		{
			EClientEventUiType.PlayPiano => "PlayPiano", 
			EClientEventUiType.FlyingFlower => "FlyingFlower", 
			_ => value.ToString(), 
		};
	}

	public static EClientEventUiType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EClientEventUiType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EClientEventUiType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EClientEventUiType.PlayPiano;
			return false;
		}
		if (!(name == "PlayPiano"))
		{
			if (name == "FlyingFlower")
			{
				value = EClientEventUiType.FlyingFlower;
				return true;
			}
			value = EClientEventUiType.PlayPiano;
			return false;
		}
		value = EClientEventUiType.PlayPiano;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "PlayPiano", "FlyingFlower" };
	}

	public static EClientEventUiType[] GetValues()
	{
		return new EClientEventUiType[2]
		{
			EClientEventUiType.PlayPiano,
			EClientEventUiType.FlyingFlower
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "PlayPiano", "FlyingFlower" };
	}
}
