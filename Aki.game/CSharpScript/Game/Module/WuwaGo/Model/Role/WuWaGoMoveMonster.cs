using System.Collections.Generic;
using Aki.TDConfigMgr.Component;

namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

public class WuWaGoMoveMonster(Vector coordinate, Rotator rotator) : WuWaGoRole((EWuWaGoRoleType)2, coordinate, rotator)
{
	private readonly List<WuWaGoGrid> FootprintsInner = new List<WuWaGoGrid>();

	public override bool Actionable => true;

	public override bool MoveAbility => true;

	public IReadOnlyList<WuWaGoGrid> Footprints => FootprintsInner;

	public bool IsTracking { get; private set; }

	public int LastSeenPlayerGridId { get; private set; }

	public bool HasObservedPlayer { get; private set; }

	public void PushFootprint(WuWaGoGrid grid)
	{
		MarkRollbackDirty();
		FootprintsInner.Add(grid);
	}

	public void ClearFootprints()
	{
		if (FootprintsInner.Count != 0)
		{
			MarkRollbackDirty();
			FootprintsInner.Clear();
		}
	}

	public WuWaGoGrid? ShiftFootprint()
	{
		if (FootprintsInner.Count == 0)
		{
			return null;
		}
		MarkRollbackDirty();
		WuWaGoGrid result = FootprintsInner[0];
		FootprintsInner.RemoveAt(0);
		return result;
	}

	public void SetIsTracking(bool value)
	{
		if (IsTracking != value)
		{
			MarkRollbackDirty();
			IsTracking = value;
		}
	}

	public void SetLastSeenPlayerGridId(int value)
	{
		if (LastSeenPlayerGridId != value)
		{
			MarkRollbackDirty();
			LastSeenPlayerGridId = value;
		}
	}

	public void SetHasObservedPlayer(bool value)
	{
		if (HasObservedPlayer != value)
		{
			MarkRollbackDirty();
			HasObservedPlayer = value;
		}
	}

	public override IRollbackCapture CaptureRollback()
	{
		return new MoveMonsterRollbackCapture(this);
	}
}
