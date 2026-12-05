using System;

namespace CSharpScript.Game.Module.SlidingBlocks;

public static class SlidingBlocksDefine_ETetrominoTypeExtensions
{
	public static string ToEnumString(this SlidingBlocksDefine.ETetrominoType value)
	{
		return value switch
		{
			SlidingBlocksDefine.ETetrominoType.I块 => "I块", 
			SlidingBlocksDefine.ETetrominoType.J块 => "J块", 
			SlidingBlocksDefine.ETetrominoType.L块 => "L块", 
			SlidingBlocksDefine.ETetrominoType.O块 => "O块", 
			SlidingBlocksDefine.ETetrominoType.S块 => "S块", 
			SlidingBlocksDefine.ETetrominoType.T块 => "T块", 
			SlidingBlocksDefine.ETetrominoType.Z块 => "Z块", 
			SlidingBlocksDefine.ETetrominoType.五连I块 => "五连I块", 
			SlidingBlocksDefine.ETetrominoType.五连T块 => "五连T块", 
			SlidingBlocksDefine.ETetrominoType.五连U块 => "五连U块", 
			SlidingBlocksDefine.ETetrominoType.五连V块 => "五连V块", 
			SlidingBlocksDefine.ETetrominoType.五连W块 => "五连W块", 
			SlidingBlocksDefine.ETetrominoType.五连X块 => "五连X块", 
			SlidingBlocksDefine.ETetrominoType.五连F块 => "五连F块", 
			SlidingBlocksDefine.ETetrominoType.五连F1块 => "五连F1块", 
			SlidingBlocksDefine.ETetrominoType.五连S块 => "五连S块", 
			SlidingBlocksDefine.ETetrominoType.五连Z块 => "五连Z块", 
			SlidingBlocksDefine.ETetrominoType.五连J块 => "五连J块", 
			SlidingBlocksDefine.ETetrominoType.五连L块 => "五连L块", 
			SlidingBlocksDefine.ETetrominoType.五连Y块 => "五连Y块", 
			SlidingBlocksDefine.ETetrominoType.五连Y1块 => "五连Y1块", 
			SlidingBlocksDefine.ETetrominoType.五连N块 => "五连N块", 
			SlidingBlocksDefine.ETetrominoType.五连N1块 => "五连N1块", 
			SlidingBlocksDefine.ETetrominoType.五连P块 => "五连P块", 
			SlidingBlocksDefine.ETetrominoType.五连Q块 => "五连Q块", 
			SlidingBlocksDefine.ETetrominoType.三连I块 => "三连I块", 
			SlidingBlocksDefine.ETetrominoType.三连V块 => "三连V块", 
			SlidingBlocksDefine.ETetrominoType.二连方块 => "二连方块", 
			_ => value.ToString(), 
		};
	}

	public static SlidingBlocksDefine.ETetrominoType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 SlidingBlocksDefine.ETetrominoType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out SlidingBlocksDefine.ETetrominoType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = SlidingBlocksDefine.ETetrominoType.I块;
			return false;
		}
		switch (name)
		{
		case "I块":
			value = SlidingBlocksDefine.ETetrominoType.I块;
			return true;
		case "J块":
			value = SlidingBlocksDefine.ETetrominoType.J块;
			return true;
		case "L块":
			value = SlidingBlocksDefine.ETetrominoType.L块;
			return true;
		case "O块":
			value = SlidingBlocksDefine.ETetrominoType.O块;
			return true;
		case "S块":
			value = SlidingBlocksDefine.ETetrominoType.S块;
			return true;
		case "T块":
			value = SlidingBlocksDefine.ETetrominoType.T块;
			return true;
		case "Z块":
			value = SlidingBlocksDefine.ETetrominoType.Z块;
			return true;
		case "五连I块":
			value = SlidingBlocksDefine.ETetrominoType.五连I块;
			return true;
		case "五连T块":
			value = SlidingBlocksDefine.ETetrominoType.五连T块;
			return true;
		case "五连U块":
			value = SlidingBlocksDefine.ETetrominoType.五连U块;
			return true;
		case "五连V块":
			value = SlidingBlocksDefine.ETetrominoType.五连V块;
			return true;
		case "五连W块":
			value = SlidingBlocksDefine.ETetrominoType.五连W块;
			return true;
		case "五连X块":
			value = SlidingBlocksDefine.ETetrominoType.五连X块;
			return true;
		case "五连F块":
			value = SlidingBlocksDefine.ETetrominoType.五连F块;
			return true;
		case "五连F1块":
			value = SlidingBlocksDefine.ETetrominoType.五连F1块;
			return true;
		case "五连S块":
			value = SlidingBlocksDefine.ETetrominoType.五连S块;
			return true;
		case "五连Z块":
			value = SlidingBlocksDefine.ETetrominoType.五连Z块;
			return true;
		case "五连J块":
			value = SlidingBlocksDefine.ETetrominoType.五连J块;
			return true;
		case "五连L块":
			value = SlidingBlocksDefine.ETetrominoType.五连L块;
			return true;
		case "五连Y块":
			value = SlidingBlocksDefine.ETetrominoType.五连Y块;
			return true;
		case "五连Y1块":
			value = SlidingBlocksDefine.ETetrominoType.五连Y1块;
			return true;
		case "五连N块":
			value = SlidingBlocksDefine.ETetrominoType.五连N块;
			return true;
		case "五连N1块":
			value = SlidingBlocksDefine.ETetrominoType.五连N1块;
			return true;
		case "五连P块":
			value = SlidingBlocksDefine.ETetrominoType.五连P块;
			return true;
		case "五连Q块":
			value = SlidingBlocksDefine.ETetrominoType.五连Q块;
			return true;
		case "三连I块":
			value = SlidingBlocksDefine.ETetrominoType.三连I块;
			return true;
		case "三连V块":
			value = SlidingBlocksDefine.ETetrominoType.三连V块;
			return true;
		case "二连方块":
			value = SlidingBlocksDefine.ETetrominoType.二连方块;
			return true;
		default:
			value = SlidingBlocksDefine.ETetrominoType.I块;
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

	public static SlidingBlocksDefine.ETetrominoType[] GetValues()
	{
		return new SlidingBlocksDefine.ETetrominoType[28]
		{
			SlidingBlocksDefine.ETetrominoType.I块,
			SlidingBlocksDefine.ETetrominoType.J块,
			SlidingBlocksDefine.ETetrominoType.L块,
			SlidingBlocksDefine.ETetrominoType.O块,
			SlidingBlocksDefine.ETetrominoType.S块,
			SlidingBlocksDefine.ETetrominoType.T块,
			SlidingBlocksDefine.ETetrominoType.Z块,
			SlidingBlocksDefine.ETetrominoType.五连I块,
			SlidingBlocksDefine.ETetrominoType.五连T块,
			SlidingBlocksDefine.ETetrominoType.五连U块,
			SlidingBlocksDefine.ETetrominoType.五连V块,
			SlidingBlocksDefine.ETetrominoType.五连W块,
			SlidingBlocksDefine.ETetrominoType.五连X块,
			SlidingBlocksDefine.ETetrominoType.五连F块,
			SlidingBlocksDefine.ETetrominoType.五连F1块,
			SlidingBlocksDefine.ETetrominoType.五连S块,
			SlidingBlocksDefine.ETetrominoType.五连Z块,
			SlidingBlocksDefine.ETetrominoType.五连J块,
			SlidingBlocksDefine.ETetrominoType.五连L块,
			SlidingBlocksDefine.ETetrominoType.五连Y块,
			SlidingBlocksDefine.ETetrominoType.五连Y1块,
			SlidingBlocksDefine.ETetrominoType.五连N块,
			SlidingBlocksDefine.ETetrominoType.五连N1块,
			SlidingBlocksDefine.ETetrominoType.五连P块,
			SlidingBlocksDefine.ETetrominoType.五连Q块,
			SlidingBlocksDefine.ETetrominoType.三连I块,
			SlidingBlocksDefine.ETetrominoType.三连V块,
			SlidingBlocksDefine.ETetrominoType.二连方块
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
