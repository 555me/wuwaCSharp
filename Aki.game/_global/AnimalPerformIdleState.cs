using CSharpScript.Game.NewWorld.Pawn.Component;

public class AnimalPerformIdleState : AnimalPerformStateBase
{
	public AnimalPerformIdleState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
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
			EcologicalInterface.IdleStart();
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
			((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "AnimalPerformIdleState OnExit");
			EcologicalInterface.IdleEnd();
		}
	}
}
