using System;

namespace Aki.Game.LevelGamePlay.BubbleBarrier;

public static class BubbleBarrierDefine
{
	public enum EBubbleEliminateReason
	{
		Match,
		Disconnect,
		Boundary
	}

	public enum EBubbleBarrierState
	{
		None,
		Static,
		Rotating,
		CorePhase,
		Finished
	}

	public enum EGridConst
	{
		Bias = 64,
		ShiftY = 7,
		ShiftZ = 14,
		Mask = 127,
		MaxConfiguredCoordinate = 31,
		MaxBubbleCount = 1024,
		InvalidSlot = -1
	}

	public const int CORE_EFFECT_PREWARM_REMAIN_COUNT = 10;

	public const int ISM_CUSTOM_DATA_TRANSPARENCY = 0;

	public const int ISM_CUSTOM_DATA_BLINK_AMPLITUDE = 1;

	public const int ISM_CUSTOM_DATA_CORE_OFFSET_X = 2;

	public const int ISM_CUSTOM_DATA_CORE_OFFSET_Y = 3;

	public const int ISM_CUSTOM_DATA_CORE_OFFSET_Z = 4;

	public const int ISM_CUSTOM_DATA_BLINK_SPEED = 5;

	public const int ISM_CUSTOM_DATA_BLINK_START_TIME = 6;

	public const int ISM_CUSTOM_DATA_BURST_START_TIME = 7;

	public const int ISM_CUSTOM_DATA_BURST_DURATION = 8;

	public const int ISM_CUSTOM_DATA_COUNT = 9;

	[StaticVariableRuleIgnore]
	public static readonly sbyte[] NeighborOffsets;

	public static readonly float[] NeighborDirs;

	static BubbleBarrierDefine()
	{
		NeighborOffsets = new sbyte[36]
		{
			1, 1, 0, 1, -1, 0, -1, 1, 0, -1,
			-1, 0, 1, 0, 1, 1, 0, -1, -1, 0,
			1, -1, 0, -1, 0, 1, 1, 0, 1, -1,
			0, -1, 1, 0, -1, -1
		};
		double num = 1.0 / Math.Sqrt(2.0);
		float[] array = new float[36];
		for (int i = 0; i < 36; i++)
		{
			array[i] = (float)((double)NeighborOffsets[i] * num);
		}
		NeighborDirs = array;
	}
}
