namespace Aki.TDConfigMgr.Action;

public class IAvgPlayRoleActionItem_SetValue
{
	public EAvgPlayRoleActionType ActionType;

	public int RoleId;

	public EAvgRolePosition? PositionConfig;

	public EAvgRoleAnimationType AnimationType;

	public bool? IsAnimationLoop;

	public EAvgVisualEffect? VisualEffect;
}
