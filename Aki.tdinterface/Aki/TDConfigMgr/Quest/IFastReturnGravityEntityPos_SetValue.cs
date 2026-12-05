using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Quest;

public class IFastReturnGravityEntityPos_SetValue
{
	public EFastReturnPosType Type;

	public int EntityId;

	public ITeleportTransitionType? TransitionOption;
}
