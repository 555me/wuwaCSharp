using UnrealEngine;

namespace CSharpScript.Game.Render;

public class PostProcessTriggerStateInsideToOutside : PostProcessTriggerStateBase
{
	protected double Timer;

	public PostProcessTriggerStateInsideToOutside(PostProcessTrigger owner, EPostProcessTriggerState state, StateMachine<PostProcessTrigger, EPostProcessTriggerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EPostProcessTriggerState? lastState)
	{
		Timer = 0.0;
		double targetDefaultValue = GetTargetDefaultValue();
		((UPostProcessComponent)((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.GetPostProcessComponent()).BlendWeight = (float)targetDefaultValue;
	}

	protected override void OnUpdate(float delta)
	{
		if (Timer > ((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.TransitionTime)
		{
			((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).StateMachine.Switch(EPostProcessTriggerState.Outside);
			return;
		}
		Timer += (double)delta / 1000.0;
		double num = MathUtils.Instance.Clamp(Timer / ((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.TransitionTime, 0.0, 1.0);
		double targetDefaultValue = GetTargetDefaultValue();
		((UPostProcessComponent)((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.GetPostProcessComponent()).BlendWeight = (float)MathUtils.Instance.Clamp(1.0 - num, 0.0, targetDefaultValue);
	}
}
