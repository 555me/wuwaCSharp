namespace Aki.TDConfigMgr.Action;

public class ISetNpcTwoPersonPerform_SetValue
{
	public ENpcGroupPerformType Type;

	public IPlayerInitiator Initiator;

	public int Target;

	public string GroupPerformMark;

	public ENpcGroupPerformNpcType NpcType;

	public EWaitInteractNpcMontageWaitType? WaitInteractNpcType;
}
