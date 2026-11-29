using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class TetrominoConfig : ITetrominoConfig
{
	public required string ShapeName { get; set; }

	public required SlidingBlocksDefine.ETetrominoType Type { get; set; }

	public required ITetrisBoard Board { get; set; }
}
