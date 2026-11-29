using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETetrisLogicTypeExtensions
{
	public static string ToEnumString(this ETetrisLogicType value)
	{
		return value switch
		{
			ETetrisLogicType.I块 => "I块", 
			ETetrisLogicType.J块 => "J块", 
			ETetrisLogicType.L块 => "L块", 
			ETetrisLogicType.O块 => "O块", 
			ETetrisLogicType.S块 => "S块", 
			ETetrisLogicType.T块 => "T块", 
			ETetrisLogicType.Z块 => "Z块", 
			ETetrisLogicType.五连I块 => "五连I块", 
			ETetrisLogicType.五连T块 => "五连T块", 
			ETetrisLogicType.五连U块 => "五连U块", 
			ETetrisLogicType.五连V块 => "五连V块", 
			ETetrisLogicType.五连W块 => "五连W块", 
			ETetrisLogicType.五连X块 => "五连X块", 
			ETetrisLogicType.五连F块 => "五连F块", 
			ETetrisLogicType.五连F1块 => "五连F1块", 
			ETetrisLogicType.五连S块 => "五连S块", 
			ETetrisLogicType.五连Z块 => "五连Z块", 
			ETetrisLogicType.五连J块 => "五连J块", 
			ETetrisLogicType.五连L块 => "五连L块", 
			ETetrisLogicType.五连Y块 => "五连Y块", 
			ETetrisLogicType.五连Y1块 => "五连Y1块", 
			ETetrisLogicType.五连N块 => "五连N块", 
			ETetrisLogicType.五连N1块 => "五连N1块", 
			ETetrisLogicType.五连P块 => "五连P块", 
			ETetrisLogicType.五连Q块 => "五连Q块", 
			ETetrisLogicType.三连I块 => "三连I块", 
			ETetrisLogicType.三连V块 => "三连V块", 
			ETetrisLogicType.二连方块 => "二连方块", 
			_ => value.ToString(), 
		};
	}

	public static ETetrisLogicType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETetrisLogicType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETetrisLogicType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETetrisLogicType.I块;
			return false;
		}
		switch (name)
		{
		case "I块":
			value = ETetrisLogicType.I块;
			return true;
		case "J块":
			value = ETetrisLogicType.J块;
			return true;
		case "L块":
			value = ETetrisLogicType.L块;
			return true;
		case "O块":
			value = ETetrisLogicType.O块;
			return true;
		case "S块":
			value = ETetrisLogicType.S块;
			return true;
		case "T块":
			value = ETetrisLogicType.T块;
			return true;
		case "Z块":
			value = ETetrisLogicType.Z块;
			return true;
		case "五连I块":
			value = ETetrisLogicType.五连I块;
			return true;
		case "五连T块":
			value = ETetrisLogicType.五连T块;
			return true;
		case "五连U块":
			value = ETetrisLogicType.五连U块;
			return true;
		case "五连V块":
			value = ETetrisLogicType.五连V块;
			return true;
		case "五连W块":
			value = ETetrisLogicType.五连W块;
			return true;
		case "五连X块":
			value = ETetrisLogicType.五连X块;
			return true;
		case "五连F块":
			value = ETetrisLogicType.五连F块;
			return true;
		case "五连F1块":
			value = ETetrisLogicType.五连F1块;
			return true;
		case "五连S块":
			value = ETetrisLogicType.五连S块;
			return true;
		case "五连Z块":
			value = ETetrisLogicType.五连Z块;
			return true;
		case "五连J块":
			value = ETetrisLogicType.五连J块;
			return true;
		case "五连L块":
			value = ETetrisLogicType.五连L块;
			return true;
		case "五连Y块":
			value = ETetrisLogicType.五连Y块;
			return true;
		case "五连Y1块":
			value = ETetrisLogicType.五连Y1块;
			return true;
		case "五连N块":
			value = ETetrisLogicType.五连N块;
			return true;
		case "五连N1块":
			value = ETetrisLogicType.五连N1块;
			return true;
		case "五连P块":
			value = ETetrisLogicType.五连P块;
			return true;
		case "五连Q块":
			value = ETetrisLogicType.五连Q块;
			return true;
		case "三连I块":
			value = ETetrisLogicType.三连I块;
			return true;
		case "三连V块":
			value = ETetrisLogicType.三连V块;
			return true;
		case "二连方块":
			value = ETetrisLogicType.二连方块;
			return true;
		default:
			value = ETetrisLogicType.I块;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[28]
		{
			"I块", "J块", "L块", "O块", "S块", "T块", "Z块", "五连I块", "五连T块", "五连U块",
			"五连V块", "五连W块", "五连X块", "五连F块", "五连F1块", "五连S块", "五连Z块", "五连J块", "五连L块", "五连Y块",
			"五连Y1块", "五连N块", "五连N1块", "五连P块", "五连Q块", "三连I块", "三连V块", "二连方块"
		};
	}

	public static ETetrisLogicType[] GetValues()
	{
		return new ETetrisLogicType[28]
		{
			ETetrisLogicType.I块,
			ETetrisLogicType.J块,
			ETetrisLogicType.L块,
			ETetrisLogicType.O块,
			ETetrisLogicType.S块,
			ETetrisLogicType.T块,
			ETetrisLogicType.Z块,
			ETetrisLogicType.五连I块,
			ETetrisLogicType.五连T块,
			ETetrisLogicType.五连U块,
			ETetrisLogicType.五连V块,
			ETetrisLogicType.五连W块,
			ETetrisLogicType.五连X块,
			ETetrisLogicType.五连F块,
			ETetrisLogicType.五连F1块,
			ETetrisLogicType.五连S块,
			ETetrisLogicType.五连Z块,
			ETetrisLogicType.五连J块,
			ETetrisLogicType.五连L块,
			ETetrisLogicType.五连Y块,
			ETetrisLogicType.五连Y1块,
			ETetrisLogicType.五连N块,
			ETetrisLogicType.五连N1块,
			ETetrisLogicType.五连P块,
			ETetrisLogicType.五连Q块,
			ETetrisLogicType.三连I块,
			ETetrisLogicType.三连V块,
			ETetrisLogicType.二连方块
		};
	}

	public static string[] GetNames()
	{
		return new string[28]
		{
			"I块", "J块", "L块", "O块", "S块", "T块", "Z块", "五连I块", "五连T块", "五连U块",
			"五连V块", "五连W块", "五连X块", "五连F块", "五连F1块", "五连S块", "五连Z块", "五连J块", "五连L块", "五连Y块",
			"五连Y1块", "五连N块", "五连N1块", "五连P块", "五连Q块", "三连I块", "三连V块", "二连方块"
		};
	}
}
