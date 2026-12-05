using System.Collections.Generic;
using CSharpScript.Game.Module.WuwaGo.Movement;
using UnrealEngine;

namespace CSharpScript.Game.Module.WuwaGo.Model;

internal class GridRollbackCapture : IRollbackCapture
{
	private readonly Vector PreCoordinate;

	private readonly WuWaGoGrid Grid;

	public GridRollbackCapture(WuWaGoGrid grid)
	{
		Grid = grid;
		PreCoordinate = Vector.Create();
		PreCoordinate.DeepCopy(Grid.Coordinate);
	}

	public void Restore()
	{
		Transform originTransform = WuWaGoModel.Instance.GameData.OriginTransform;
		if (originTransform == null)
		{
			return;
		}
		Vector coordinate = Grid.Coordinate;
		if (!coordinate.Equals(PreCoordinate, 9.999999747378752E-05))
		{
			AActor applique = Grid.Applique;
			if (applique != null && ((UnrealObject)applique).IsValid())
			{
				WuWaGoActorMoveHelper.SnapMoveTargetsByGridCoordinateDelta(originTransform, coordinate, PreCoordinate, new List<IWuWaGoWorldMoveTarget>
				{
					new WuWaGoWorldMoveTarget
					{
						Actor = applique
					}
				});
			}
			Grid.SetCoordinate(PreCoordinate);
		}
	}
}
