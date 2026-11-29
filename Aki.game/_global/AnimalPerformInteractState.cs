using CSharpScript.Game.NewWorld.Pawn.Component;

public class AnimalPerformInteractState : AnimalPerformStateBase
{
	public AnimalPerformInteractState(Entity owner, EAnimalPerformState state, StateMachine<Entity, EAnimalPerformState>? stateMachine = null)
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
			EcologicalInterface.InteractStart();
			float ActionTime = 0f;
			EcologicalInterface.GetCurrentActionTime(ref ActionTime);
			base.ActionTime = ActionTime;
		}
	}

	protected override void OnExit(EAnimalPerformState nextState)
	{
		if (EcologicalInterface != null)
		{
			BaseTagComponent component = ((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<BaseTagComponent>();
			if (component.HasTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]))
			{
				component.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.随机表演"]);
				component.AddTag(GameplayTagDefine.EGameplayTagId["动物.Common.状态标识.交互.站起"]);
			}
			component.RemoveTag(GameplayTagDefine.EGameplayTagId["动物.Common.通知标识.交互"]);
			((StateBase<Entity, EAnimalPerformState>)(object)this).Owner.GetComponent<PawnInteractNewComponent>()?.SetInteractionState(canInteraction: true, "AnimalPerformInteractState OnExit");
			EcologicalInterface.InteractEnd();
		}
	}
}
