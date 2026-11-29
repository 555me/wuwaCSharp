using CSharpScript.Game.Common.Event;

public class NpcPerformImpactedState : NpcPerformBaseState
{
	public NpcPerformImpactedState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		if (component != null && component.IsMontagePlaying())
		{
			component.StopPerformMontage(EPerformMode.Ecology, new IStopMontageParam
			{
				Method = EStopMethod.BlendOut,
				BlendOutTime = 0f
			});
		}
		EventSystem.Instance.EmitWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnNpcBeenImpactedStart);
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		EventSystem.Instance.EmitWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner, EEventName.OnNpcBeenImpactedEnd);
	}
}
