using Aki.Config;

namespace CSharpScript.Game.Guide.StepInfo;

internal class FinishState : StateBase<GuideStepInfo, EGuideStepState>
{
	public FinishState(GuideStepInfo owner, EGuideStepState state, StateMachine<GuideStepInfo, EGuideStepState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EGuideStepState? lastState)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		GuideStep config = base.Owner.Config;
		if (config.ContentType == 4)
		{
			GuideModel.Instance.RemoveFocusGuideGroupFromView(base.Owner.OwnerGroup);
		}
		base.Owner.OwnerGroup.PumpStep();
	}
}
