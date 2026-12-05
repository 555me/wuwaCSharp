using System;

namespace CSharpScript.Game.Module.SlidingBlocks;

public static class SlidingBlocksDefine_EAddMinoReasonExtensions
{
	public static string ToEnumString(this SlidingBlocksDefine.EAddMinoReason value)
	{
		return value switch
		{
			SlidingBlocksDefine.EAddMinoReason.LineClearFall => "LineClearFall", 
			SlidingBlocksDefine.EAddMinoReason.CreatePresetMino => "CreatePresetMino", 
			SlidingBlocksDefine.EAddMinoReason.TetrominoLock => "TetrominoLock", 
			_ => value.ToString(), 
		};
	}

	public static SlidingBlocksDefine.EAddMinoReason FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 SlidingBlocksDefine.EAddMinoReason 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out SlidingBlocksDefine.EAddMinoReason value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = SlidingBlocksDefine.EAddMinoReason.LineClearFall;
			return false;
		}
		switch (name)
		{
		case "LineClearFall":
			value = SlidingBlocksDefine.EAddMinoReason.LineClearFall;
			return true;
		case "CreatePresetMino":
			value = SlidingBlocksDefine.EAddMinoReason.CreatePresetMino;
			return true;
		case "TetrominoLock":
			value = SlidingBlocksDefine.EAddMinoReason.TetrominoLock;
			return true;
		default:
			value = SlidingBlocksDefine.EAddMinoReason.LineClearFall;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LineClearFall", "CreatePresetMino", "TetrominoLock" };
	}

	public static SlidingBlocksDefine.EAddMinoReason[] GetValues()
	{
		return new SlidingBlocksDefine.EAddMinoReason[3]
		{
			SlidingBlocksDefine.EAddMinoReason.LineClearFall,
			SlidingBlocksDefine.EAddMinoReason.CreatePresetMino,
			SlidingBlocksDefine.EAddMinoReason.TetrominoLock
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LineClearFall", "CreatePresetMino", "TetrominoLock" };
	}
}
