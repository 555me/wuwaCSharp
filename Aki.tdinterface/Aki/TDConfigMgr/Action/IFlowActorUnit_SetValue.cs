namespace Aki.TDConfigMgr.Action;

public class IFlowActorUnit_SetValue
{
	public int EntityId;

	public int TalkerId;

	public bool IsPlayer;

	public bool IsResetPosition;

	public string? SeqFacePath;

	public IActorInitialState? InitialState;

	public string? EdTrialCharacterTemplate;
}
