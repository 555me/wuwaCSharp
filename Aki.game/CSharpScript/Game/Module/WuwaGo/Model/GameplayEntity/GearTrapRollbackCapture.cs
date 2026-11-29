namespace CSharpScript.Game.Module.WuwaGo.Model.GameplayEntity;

public class GearTrapRollbackCapture : GameplayEntityRollbackCapture<WuWaGoGearTrapEntity>
{
	private readonly Vector MoveDirection;

	private readonly Vector Position;

	private readonly Vector Coordinate;

	private readonly Rotator Rotator;

	private readonly int? PendingAttackTargetUnitId;

	public GearTrapRollbackCapture(WuWaGoGearTrapEntity entity)
		: base(entity)
	{
		MoveDirection = Vector.Create();
		MoveDirection.DeepCopy(entity.MoveDirection);
		Position = Vector.Create();
		Position.DeepCopy(entity.Position);
		Coordinate = Vector.Create();
		Coordinate.DeepCopy(entity.Coordinate);
		Rotator = Rotator.Create();
		Rotator.DeepCopy(entity.Rotator);
		PendingAttackTargetUnitId = entity.PeekPendingAttackTargetUnitId();
	}

	public override void Restore()
	{
		base.Restore();
		Entity.UpdatePosition(Position);
		Entity.SetCoordinate(Coordinate);
		Entity.SetRotator(Rotator);
		Entity.SetMoveDirection(MoveDirection);
		Entity.SetPendingAttackTargetUnitIdForRollback(PendingAttackTargetUnitId);
	}
}
