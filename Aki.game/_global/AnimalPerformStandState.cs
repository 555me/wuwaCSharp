using CSharpScript.Game.NewWorld.Pawn.Component;

public class AnimalPerformStandState : AnimalPerformStateBase
{
	public AnimalPerformStandState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	protected override void OnEnter(EAnimalPerformState? lastState)
	{
		if (EcologicalInterface != null)
		{
			EcologicalInterface.NoneStateStart();
		}
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		if (EcologicalInterface != null)
		{
			((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: false, "AnimalPerformStandState OnExit");
			EcologicalInterface.NoneStateEnd();
		}
	}
}
