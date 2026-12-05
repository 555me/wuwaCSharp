using CSharpScript.Core.Common;

namespace CSharpScript.Game.Module.SlidingBlocks;

public class SlidingBlocksDefine
{
	public enum EGameStage
	{
		None,
		Init,
		GameRunning,
		WaitSettlement,
		Settlement,
		WaitDestroy,
		GameEnd
	}

	public enum EGameEndReason
	{
		None,
		InitFail,
		NormalModeEnd,
		MainLineModeEnd,
		SqueezePlayer,
		MinoOverHeight,
		ClickClose
	}

	[EnumExtensions]
	public enum EAddMinoReason
	{
		[EnumStringMember("LineClearFall")]
		LineClearFall,
		[EnumStringMember("CreatePresetMino")]
		CreatePresetMino,
		[EnumStringMember("TetrominoLock")]
		TetrominoLock
	}

	[EnumExtensions]
	public enum ERemoveMinoReason
	{
		[EnumStringMember("LineClearFall")]
		LineClearFall,
		[EnumStringMember("LineClear")]
		LineClear
	}

	public enum ECheckCanMoveResult
	{
		None,
		BeyondGrid,
		Occupation
	}

	[EnumExtensions]
	public enum ETetrominoType
	{
		[EnumStringMember("I块")]
		I块,
		[EnumStringMember("J块")]
		J块,
		[EnumStringMember("L块")]
		L块,
		[EnumStringMember("O块")]
		O块,
		[EnumStringMember("S块")]
		S块,
		[EnumStringMember("T块")]
		T块,
		[EnumStringMember("Z块")]
		Z块,
		[EnumStringMember("五连I块")]
		五连I块,
		[EnumStringMember("五连T块")]
		五连T块,
		[EnumStringMember("五连U块")]
		五连U块,
		[EnumStringMember("五连V块")]
		五连V块,
		[EnumStringMember("五连W块")]
		五连W块,
		[EnumStringMember("五连X块")]
		五连X块,
		[EnumStringMember("五连F块")]
		五连F块,
		[EnumStringMember("五连F1块")]
		五连F1块,
		[EnumStringMember("五连S块")]
		五连S块,
		[EnumStringMember("五连Z块")]
		五连Z块,
		[EnumStringMember("五连J块")]
		五连J块,
		[EnumStringMember("五连L块")]
		五连L块,
		[EnumStringMember("五连Y块")]
		五连Y块,
		[EnumStringMember("五连Y1块")]
		五连Y1块,
		[EnumStringMember("五连N块")]
		五连N块,
		[EnumStringMember("五连N1块")]
		五连N1块,
		[EnumStringMember("五连P块")]
		五连P块,
		[EnumStringMember("五连Q块")]
		五连Q块,
		[EnumStringMember("三连I块")]
		三连I块,
		[EnumStringMember("三连V块")]
		三连V块,
		[EnumStringMember("二连方块")]
		二连方块
	}

	public enum ETetrominoBorad
	{
		二乘二 = 2,
		三乘三,
		四乘四,
		五乘五
	}

	public enum EMinoParent
	{
		Board,
		Tetromino
	}

	public enum ETetrominoRotateState
	{
		角度0,
		角度90,
		角度180,
		角度270
	}

	public const string BoxMeshPath = "/Engine/BasicShapes/Cube.Cube";

	public const int TetrominoFallingSpeed = 1;
}
