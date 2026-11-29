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
