namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

internal class MovableFloorRollbackCapture : GameplayEntityRollbackCapture<WuWaGoMovableFloorEntity>
{
	private readonly int CurrentStateIndex;

	private readonly Vector Coordinate;

	public MovableFloorRollbackCapture(WuWaGoMovableFloorEntity entity)
		: base(entity)
	{
		CurrentStateIndex = entity.StateIndex;
		Coordinate = Vector.Create();
		Coordinate.DeepCopy(entity.Coordinate);
	}

	public override void Restore()
	{
		base.Restore();
		Entity.RestoreMoveStateForRollback(CurrentStateIndex);
		Entity.SetCoordinate(Coordinate);
	}
}
