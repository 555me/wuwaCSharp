using System;

namespace CSharpScript.Game.Module.SlidingBlocks;

public static class SlidingBlocksDefine_ERemoveMinoReasonExtensions
{
	public static string ToEnumString(this SlidingBlocksDefine.ERemoveMinoReason value)
	{
		return value switch
		{
			SlidingBlocksDefine.ERemoveMinoReason.LineClearFall => "LineClearFall", 
			SlidingBlocksDefine.ERemoveMinoReason.LineClear => "LineClear", 
			_ => value.ToString(), 
		};
	}

	public static SlidingBlocksDefine.ERemoveMinoReason FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 SlidingBlocksDefine.ERemoveMinoReason 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out SlidingBlocksDefine.ERemoveMinoReason value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = SlidingBlocksDefine.ERemoveMinoReason.LineClearFall;
			return false;
		}
		if (!(name == "LineClearFall"))
		{
			if (name == "LineClear")
			{
				value = SlidingBlocksDefine.ERemoveMinoReason.LineClear;
				return true;
			}
			value = SlidingBlocksDefine.ERemoveMinoReason.LineClearFall;
			return false;
		}
		value = SlidingBlocksDefine.ERemoveMinoReason.LineClearFall;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "LineClearFall", "LineClear" };
	}

	public static SlidingBlocksDefine.ERemoveMinoReason[] GetValues()
	{
		return new SlidingBlocksDefine.ERemoveMinoReason[2]
		{
			SlidingBlocksDefine.ERemoveMinoReason.LineClearFall,
			SlidingBlocksDefine.ERemoveMinoReason.LineClear
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "LineClearFall", "LineClear" };
	}
}
