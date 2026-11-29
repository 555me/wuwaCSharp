using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Model;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Movement;

public class WuWaGoGridController(WuWaGoGrid grid)
{
	public readonly WuWaGoGrid Grid = grid;

	public IWuWaGoGridRelocationRequest CreateRelocationRequest(Vector targetCoordinate)
	{
		Vector val = Vector.Create((IVector)(object)Grid.Coordinate);
		Vector val2 = Vector.Create((IVector)(object)targetCoordinate);
		return new WuWaGoGridRelocationRequest
		{
			GridController = this,
			Grid = Grid,
			StartCoordinate = val,
			TargetCoordinate = val2,
			OldKey = WuWaGoUtil.GetCoordinateKeyByVector(val),
			TargetKey = WuWaGoUtil.GetCoordinateKeyByVector(val2),
			Participants = Grid.SnapshotMoveParticipants()
		};
	}

	public List<IWuWaGoWorldMoveTarget> BuildWorldMoveTargets(IWuWaGoGridRelocationRequest request)
	{
		List<IWuWaGoWorldMoveTarget> list = new List<IWuWaGoWorldMoveTarget>();
		foreach (IWuWaGoGridMoveParticipant participant in request.Participants)
		{
			IWuWaGoWorldMoveTarget wuWaGoWorldMoveTarget = participant.CreateWorldMoveTarget?.Invoke(request);
			if (wuWaGoWorldMoveTarget != null)
			{
				list.Add(wuWaGoWorldMoveTarget);
			}
		}
		return WuWaGoActorMoveHelper.BuildGridMoveTargets(request.Grid, null, null, list);
	}
}
