using System;
using Aki.TDConfigMgr.Action;

namespace CSharpScript.Game.LevelGamePlay.TuningStand;

public class TuningGridData
{
	private int IndexInner;

	public bool IsStatic = true;

	public int[] GridLoc = new int[2] { -1, -1 };

	public ETuningStandGridType GridType;

	public EGridMainType GridMainType;

	public int GridValue;

	public ITuningStateData StaticState = new TuningStateData
	{
		State = EGridBelongType.Empty
	};

	public ITuningStateData DynamicState = new TuningStateData
	{
		State = EGridBelongType.Empty
	};

	public int Index
	{
		get
		{
			return IndexInner;
		}
		set
		{
			IndexInner = value;
			GridLoc[0] = (int)Math.Floor((float)Index / 7f);
			GridLoc[1] = Index % 7;
		}
	}

	public ITuningStateData GetCurGridState()
	{
		if (!IsStatic)
		{
			return DynamicState;
		}
		return StaticState;
	}

	public double GetCenterDistance()
	{
		return Math.Abs(GridLoc[0] - (int)Math.Floor(2.5)) + Math.Abs(GridLoc[1] - (int)Math.Floor(3.5));
	}
}
