using UnrealEngine;

namespace CSharpScript.Game.Render;

public class PostProcessTriggerStateOutside : PostProcessTriggerStateBase
{
	public PostProcessTriggerStateOutside(PostProcessTrigger owner, EPostProcessTriggerState state, StateMachine<PostProcessTrigger, EPostProcessTriggerState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EPostProcessTriggerState? lastState)
	{
		((UPostProcessComponent)((StateBase<PostProcessTrigger, EPostProcessTriggerState>)(object)this).Owner.GetPostProcessComponent()).BlendWeight = 0f;
	}
}
