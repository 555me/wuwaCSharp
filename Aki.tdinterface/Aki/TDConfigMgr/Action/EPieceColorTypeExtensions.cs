using System;

namespace Aki.TDConfigMgr.Action;

public static class EPieceColorTypeExtensions
{
	public static string ToEnumString(this EPieceColorType value)
	{
		return value switch
		{
			EPieceColorType.White => "White", 
			EPieceColorType.Red => "Red", 
			EPieceColorType.Yellow => "Yellow", 
			EPieceColorType.Blue => "Blue", 
			EPieceColorType.Green => "Green", 
			EPieceColorType.Gray => "Gray", 
			_ => value.ToString(), 
		};
	}

	public static EPieceColorType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPieceColorType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPieceColorType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPieceColorType.White;
			return false;
		}
		switch (name)
		{
		case "White":
			value = EPieceColorType.White;
			return true;
		case "Red":
			value = EPieceColorType.Red;
			return true;
		case "Yellow":
			value = EPieceColorType.Yellow;
			return true;
		case "Blue":
			value = EPieceColorType.Blue;
			return true;
		case "Green":
			value = EPieceColorType.Green;
			return true;
		case "Gray":
			value = EPieceColorType.Gray;
			return true;
		default:
			value = EPieceColorType.White;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "White", "Red", "Yellow", "Blue", "Green", "Gray" };
	}

	public static EPieceColorType[] GetValues()
	{
		return new EPieceColorType[6]
		{
			EPieceColorType.White,
			EPieceColorType.Red,
			EPieceColorType.Yellow,
			EPieceColorType.Blue,
			EPieceColorType.Green,
			EPieceColorType.Gray
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "White", "Red", "Yellow", "Blue", "Green", "Gray" };
	}
}
