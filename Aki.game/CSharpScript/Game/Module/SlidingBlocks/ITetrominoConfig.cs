using Aki.TDConfigMgr.Quest;

namespace CSharpScript.Game.Module.SlidingBlocks;

public interface ITetrominoConfig
{
	string ShapeName { get; set; }

	SlidingBlocksDefine.ETetrominoType Type { get; set; }

	ITetrisBoard Board { get; set; }
}
