namespace CSharpScript.Game.Guide.GroupInfo;

public class ExecutingState : StateBase<GuideGroupInfo, EGuideGroupState>
{
	public ExecutingState(GuideGroupInfo owner, EGuideGroupState state, StateMachine<GuideGroupInfo, EGuideGroupState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EGuideGroupState? lastState)
	{
		base.Owner.PumpStep();
	}
}
