namespace Aki.TDConfigMgr.Action;

public class MoveWithSpline_SetValue
{
	public ISplineMoveTargetType MoveTarget;

	public int SplineEntityId;

	public ICheckClimb? CheckClimb;

	public IMoveOnWallConfig? MoveOnWallConfig;

	public EMoveSpeed? MoveState;

	public int? StartPointIndex;

	public int? EndPointIndex;

	public bool? IsFollowStrictly;

	public bool? IsForceToFirstPoint;

	public bool? IsLookDir;

	public INpcFollowConfig? NpcFollow;

	public bool? NpcCollisionEnabled;
}
