using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IFailedTeleport_SetValue
{
	public PosA Position;

	public int? PositionEntityId;

	public bool IsConfirm;

	public int ConfirmId;

	public ITeleportTransitionType? TransitionOption;

	public bool? GravityFlip;
}
