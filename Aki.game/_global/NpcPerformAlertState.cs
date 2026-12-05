using CSharpScript.Game;
using CSharpScript.Game.Common.Event;

public class NpcPerformAlertState : NpcPerformBaseState
{
	private const int TURN_SPEED = 20000;

	public NpcPerformAlertState(EntityHandle owner, ENpcPerformState state, StateMachine<EntityHandle, ENpcPerformState>? stateMachine = null)
		: base(owner, state, stateMachine)
	{
	}

	public override bool CanChangeFrom(ENpcPerformState fromState)
	{
		CommonNpcPerformComponent component = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CommonNpcPerformComponent>();
		CharacterAiComponent component2 = ((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterAiComponent>();
		if (component2 != null)
		{
			AiController aiController = component2.AiController;
			if (aiController != null)
			{
				AiAlertClass aiAlert = aiController.AiAlert;
				if (aiAlert != null && aiAlert.AiAlertConfig.HasValue && fromState == ENpcPerformState.Idle)
				{
					return !component.IsInPlot;
				}
			}
		}
		return false;
	}

	protected override void OnEnter(ENpcPerformState? lastState)
	{
		if (Global.BaseCharacter != null)
		{
			CharacterActorComponent characterActorComponent = Global.BaseCharacter.CharacterActorComponent;
			AiControllerLibrary.TurnToTarget(((Entity)((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity).GetComponent<CharacterActorComponent>(), characterActorComponent.ActorLocationProxy, 20000f);
			EventSystem.Instance.AddWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnStalkAlertLifted, OnStalkAlertLifted);
		}
	}

	protected override void OnExit(ENpcPerformState nextState)
	{
		EventSystem.Instance.RemoveWithTarget(((StateBase<EntityHandle, ENpcPerformState>)(object)this).Owner.Entity, EEventName.OnStalkAlertLifted, OnStalkAlertLifted);
	}

	private void OnStalkAlertLifted()
	{
		((StateBase<EntityHandle, ENpcPerformState>)(object)this).StateMachine.Switch(ENpcPerformState.Idle);
	}
}
