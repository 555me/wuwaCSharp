namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IMoveWithSplineT
{
	public TSplineMoveTargetUnion MoveTarget { get; set; }

	public int SplineEntityId { get; set; }

	public ICheckClimbT CheckClimb { get; set; }

	public IMoveOnWallConfigT MoveOnWallConfig { get; set; }

	public EMoveSpeed MoveState { get; set; }

	public int StartPointIndex { get; set; }

	public int EndPointIndex { get; set; }

	public bool IsFollowStrictly { get; set; }

	public bool IsForceToFirstPoint { get; set; }

	public bool IsLookDir { get; set; }

	public INpcFollowConfigT NpcFollow { get; set; }

	public bool NpcCollisionEnabled { get; set; }

	public byte NullMask { get; set; }

	public IMoveWithSplineT()
	{
		MoveTarget = null;
		SplineEntityId = 0;
		CheckClimb = null;
		MoveOnWallConfig = null;
		MoveState = EMoveSpeed.None;
		StartPointIndex = 0;
		EndPointIndex = 0;
		IsFollowStrictly = false;
		IsForceToFirstPoint = false;
		IsLookDir = false;
		NpcFollow = null;
		NpcCollisionEnabled = false;
		NullMask = 0;
	}
}
