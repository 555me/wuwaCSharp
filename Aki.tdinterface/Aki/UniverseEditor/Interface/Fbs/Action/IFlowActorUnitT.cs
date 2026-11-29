namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IFlowActorUnitT
{
	public int EntityId { get; set; }

	public int TalkerId { get; set; }

	public bool IsPlayer { get; set; }

	public bool IsResetPosition { get; set; }

	public string SeqFacePath { get; set; }

	public IActorInitialStateT InitialState { get; set; }

	public IFlowActorUnitT()
	{
		EntityId = 0;
		TalkerId = 0;
		IsPlayer = false;
		IsResetPosition = false;
		SeqFacePath = null;
		InitialState = null;
	}
}
