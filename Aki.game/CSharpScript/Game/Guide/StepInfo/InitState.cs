namespace CSharpScript.Game.Guide.StepInfo;

internal class InitState : StateBase<GuideStepInfo, EGuideStepState>
{
	public InitState(GuideStepInfo owner, EGuideStepState state, StateMachine<GuideStepInfo, EGuideStepState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}
}
