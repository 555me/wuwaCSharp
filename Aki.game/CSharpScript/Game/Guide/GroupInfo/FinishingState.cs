namespace CSharpScript.Game.Guide.GroupInfo;

public class FinishingState : StateBase<GuideGroupInfo, EGuideGroupState>
{
	public FinishingState(GuideGroupInfo owner, EGuideGroupState state, StateMachine<GuideGroupInfo, EGuideGroupState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EGuideGroupState? lastState)
	{
		if (base.Owner.IsStandalone)
		{
			base.Owner.NotifyStandaloneEnded(finished: true);
			return;
		}
		bool isFake = base.Owner.IsFake;
		GuideController.Instance.FinishGuide(base.Owner.Id, isFake);
		if (base.Owner.FinishPromise != null)
		{
			base.Owner.FinishPromise.SetResult();
			base.Owner.FinishPromise = null;
		}
	}
}
