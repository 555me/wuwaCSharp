namespace CSharpScript.Game.Module.WuwaGo.Model.Role;

public class RoleRollbackCapture<TRole> : ActorWorldRollbackCapture<TRole> where TRole : WuWaGoRole
{
	private readonly int Hp;

	private readonly int StandGridId;

	private readonly Vector Coordinate;

	private readonly Rotator Rotator;

	private readonly bool IsClimbing;

	protected TRole Role => Unit;

	public RoleRollbackCapture(TRole role)
		: base(role)
	{
		Hp = role.Hp;
		StandGridId = role.StandGridId;
		Coordinate = Vector.Create();
		Coordinate.DeepCopy(role.Coordinate);
		Rotator = Rotator.Create();
		Rotator.DeepCopy(role.Rotator);
		IsClimbing = role.IsClimbing;
	}

	public override void Restore()
	{
		Role.SetHp(Hp);
		Role.SetRotator(Rotator);
		Role.SetIsClimbing(IsClimbing);
		WuWaGoGrid wuWaGoGrid = ((StandGridId == 0) ? null : WuWaGoModel.Instance.GetGridById(StandGridId));
		Role.SetStandGrid(wuWaGoGrid);
		if (wuWaGoGrid == null)
		{
			Role.SetCoordinate(Coordinate);
		}
		RestoreActorWorldTransform();
		Role.ClearMaterialHandles();
	}
}
