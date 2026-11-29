public class AnimalPerformUnderAttackState : AnimalPerformStateBase
{
	private const float BLEND_OUT_TIME = 0.25f;

	public AnimalPerformUnderAttackState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EAnimalPerformState? lastState)
	{
		if (EcologicalInterface != null)
		{
			if (lastState == EAnimalPerformState.Born)
			{
				AnimalEcologicalInterface.StateMachineInitializationComplete();
			}
			EcologicalInterface.UnderAttackStart();
			float ActionTime = 0f;
			EcologicalInterface.GetCurrentActionTime(ref ActionTime);
			base.ActionTime = ActionTime - 0.25f;
		}
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		if (EcologicalInterface != null)
		{
			EcologicalInterface.UnderAttackEnd();
		}
	}
}
