public class AnimalPerformAlertState : AnimalPerformStateBase
{
	public AnimalPerformAlertState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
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
			EcologicalInterface.AlertStart();
			float ActionTime = 0f;
			EcologicalInterface.GetCurrentActionTime(ref ActionTime);
			base.ActionTime = ActionTime;
		}
	}

	protected override void OnUpdate(float delta)
	{
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		if (EcologicalInterface != null)
		{
			EcologicalInterface.AlertEnd();
		}
	}
}
