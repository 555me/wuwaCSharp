using System.Collections.Generic;

namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

internal class MoveMonsterRollbackCapture : RoleRollbackCapture<WuWaGoMoveMonster>
{
	private readonly List<int> FootprintIds;

	private readonly bool IsTracking;

	private readonly int LastSeenPlayerGridId;

	private readonly bool HasObservedPlayer;

	public MoveMonsterRollbackCapture(WuWaGoMoveMonster monster)
		: base(monster)
	{
		FootprintIds = new List<int>();
		foreach (WuWaGoGrid footprint in monster.Footprints)
		{
			FootprintIds.Add(footprint.Id);
		}
		IsTracking = monster.IsTracking;
		LastSeenPlayerGridId = monster.LastSeenPlayerGridId;
		HasObservedPlayer = monster.HasObservedPlayer;
	}

	public override void Restore()
	{
		base.Restore();
		Role.ClearFootprints();
		WuWaGoModel instance = WuWaGoModel.Instance;
		foreach (int footprintId in FootprintIds)
		{
			WuWaGoGrid wuWaGoGrid = instance?.GetGridById(footprintId);
			if (wuWaGoGrid != null)
			{
				Role.PushFootprint(wuWaGoGrid);
			}
		}
		Role.SetIsTracking(IsTracking);
		Role.SetLastSeenPlayerGridId(LastSeenPlayerGridId);
		Role.SetHasObservedPlayer(HasObservedPlayer);
	}
}
