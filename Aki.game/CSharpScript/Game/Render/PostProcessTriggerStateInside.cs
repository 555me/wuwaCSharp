using UnrealEngine;

namespace CSharpScript.Game.Render;

public class PostProcessTriggerStateInside : PostProcessTriggerStateBase
{
	private double LastInnerValue;

	private bool IsTickingState;

	private double Timer;

	public PostProcessTriggerStateInside(PostProcessTrigger owner, EPostProcessTriggerState state, StateMachine<PostProcessTrigger, EPostProcessTriggerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EPostProcessTriggerState? lastState)
	{
		double targetDefaultValue = GetTargetDefaultValue();
		((UPostProcessComponent)((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.GetPostProcessComponent()).BlendWeight = (float)targetDefaultValue;
		LastInnerValue = targetDefaultValue;
		IsTickingState = false;
		Timer = 0.0;
	}

	protected override void OnUpdate(float delta)
	{
		double targetDefaultValue = GetTargetDefaultValue();
		if (IsTickingState)
		{
			Timer += (double)delta / 1000.0;
			double num = MathUtils.Instance.Clamp(Timer / ((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.TransitionTime, 0.0, 1.0);
			((UPostProcessComponent)((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.GetPostProcessComponent()).BlendWeight = (float)MathUtils.Instance.Lerp(LastInnerValue, targetDefaultValue, num);
			if (num >= 1.0)
			{
				IsTickingState = false;
				Timer = 0.0;
				LastInnerValue = targetDefaultValue;
			}
		}
		else if (LastInnerValue != targetDefaultValue)
		{
			IsTickingState = true;
			Timer = 0.0;
		}
	}
}
